// Runs against a real bridge and an EMPTY database, whose tables it fills with junk:
//   BRIDGE_URL, BRIDGE_TOKEN   the bridge
//   PSQL, PSQL_URL             the psql program, and the same database for it
//   node --test bridge.test.mjs
import test from "node:test";
import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { randomUUID } from "node:crypto";

const { BRIDGE_URL, BRIDGE_TOKEN, PSQL, PSQL_URL } = process.env;

async function raw(path, body, token = BRIDGE_TOKEN) {
	const response = await fetch(`${BRIDGE_URL}/v1/${path}`, {
		method: "POST",
		headers: { "content-type": "application/json", authorization: `Bearer ${token}` },
		body: JSON.stringify(body),
	});
	const text = await response.text();
	return { status: response.status, body: text ? JSON.parse(text) : null };
}

async function call(path, body) {
	const answer = await raw(path, body);
	assert.equal(answer.status, 200, `${path}: ${JSON.stringify(answer)}`);
	return answer.body;
}

const sql = text => execFileSync(PSQL, [PSQL_URL, "-X", "-A", "-t", "-c", text], { encoding: "utf8" }).trim();
const open = async (server, more = {}) => {
	const session = randomUUID();
	return { session, ...(await call("open", { server, session, ...more })) };
};
const goSilent = session => sql(`UPDATE dorkrp_servers SET seen_at = now() - interval '2 minutes' WHERE session = '${session}'`);

let next = 76561190000000000n;
const someone = () => String(next++);
const save = (session, player, money, more = {}) => call("save", { session, players: [{ player, record: { Money: money }, ...more }] });
const money = async (session, player) => (await call("player", { session, player })).record?.Money;

test("an empty database takes one server's files, and others wait for it", async () => {
	const first = await open("first");
	assert.equal(first.status, "import");
	const second = await open("second");
	assert.equal(second.status, "busy");

	await call("import", { session: first.session, players: { "76561198000000001": { Version: 1, Name: "Ana Ñ 🚗", Money: 1234, Rank: 2, Playtime: 99.5, LastSeen: "2026-01-02T03:04:05.1234567Z", Later: { a: [1] } } } });
	await call("import", { session: first.session, documents: { "admin/bans.json": '{"1":{"Name":"x"}}' }, done: true });
	// Sent again because the answer got lost: nothing happens.
	await call("import", { session: first.session, documents: { "admin/bans.json": "{}" }, done: true });

	const again = await call("open", { server: "first", session: first.session });
	assert.equal(again.status, "ok");
	assert.deepEqual(again.documents, { "admin/bans.json": '{"1":{"Name":"x"}}' });

	const other = await call("open", { server: "second", session: second.session });
	assert.deepEqual(other.documents, again.documents, "both servers have the same data");
	const { record } = await call("claim", { session: second.session, player: "76561198000000001" });
	assert.deepEqual(record, { Version: 1, Later: { a: [1] }, Name: "Ana Ñ 🚗", Money: 1234, Rank: 2, Playtime: 99.5, LastSeen: "2026-01-02T03:04:05.123456Z" });
});

test("only the right token gets in", async () => {
	assert.equal((await raw("open", { server: "x", session: "x" }, "wrong")).status, 401);
	assert.equal((await raw("open", { server: "x", session: "x" }, "")).status, 401);
	assert.equal((await fetch(`${BRIDGE_URL}/health`)).status, 401);
});

test("a player is on one server at a time", async () => {
	const a = await open("a"), b = await open("b"), id = someone();
	assert.deepEqual(await call("claim", { session: a.session, player: id }), { status: "ok", record: null, server: null });
	assert.deepEqual(await call("claim", { session: b.session, player: id }), { status: "busy", record: null, server: "a" });

	// B can't write somebody who is on A.
	assert.deepEqual(await save(b.session, id, 999999), { lost: [id] });
	assert.deepEqual(await save(a.session, id, 500, { release: true }), { lost: [] });
	assert.equal((await call("claim", { session: b.session, player: id })).record.Money, 500);
	// A letter from A that was late.
	assert.deepEqual(await save(a.session, id, 100), { lost: [id] });
	assert.equal(await money(a.session, id), 500);
});

test("many servers wanting one player: exactly one gets them", async () => {
	const servers = await Promise.all([...Array(8).keys()].map(i => open(`race ${i}`)));
	for (let round = 0; round < 15; round++) {
		const id = someone();
		const answers = await Promise.all(servers.map(x => call("claim", { session: x.session, player: id })));
		assert.equal(answers.filter(x => x.status === "ok").length, 1);
	}
});

test("a server that died lets go of its players", async () => {
	const a = await open("dies"), b = await open("lives"), id = someone();
	await call("claim", { session: a.session, player: id });
	await save(a.session, id, 70);
	goSilent(a.session);
	assert.equal((await call("claim", { session: b.session, player: id })).record.Money, 70);
	// It was only asleep.
	assert.deepEqual(await save(a.session, id, 1), { lost: [id] });
});

test("starting again under the same name replaces the old one at once", async () => {
	const old = await open("same"), id = someone();
	await call("claim", { session: old.session, player: id });
	const fresh = await open("same");
	assert.equal((await raw("save", { session: old.session, players: [{ player: id, record: { Money: 5 } }] })).status, 409);
	assert.equal((await raw("sync", { session: old.session, since: 0 })).status, 409);
	assert.equal((await call("claim", { session: fresh.session, player: id })).status, "ok");
});

test("what a crashed server hadn't saved is used once, and only while it's the newest", async () => {
	const a = await open("crash"), b = await open("bystander"), here = someone(), moved = someone();
	for (const id of [here, moved]) { await call("claim", { session: a.session, player: id }); await save(a.session, id, 10); }
	goSilent(a.session);
	// One of them went on playing elsewhere and spent money.
	await call("claim", { session: b.session, player: moved });
	await save(b.session, moved, 3);

	const unsaved = { players: [here, moved].map(player => ({ player, record: { Money: 80 }, release: true })), documents: [{ path: "crash.json", set: [{ at: ["x"], to: 1 }] }] };
	const back = await open("crash", { previous: a.session, unsaved });
	assert.equal(back.recovered, true);
	assert.equal(back.documents["crash.json"], '{"x":1}');
	assert.equal(await money(back.session, here), 80);
	assert.equal(await money(back.session, moved), 3);
	assert.equal((await call("claim", { session: b.session, player: here })).status, "ok", "nobody is left locked");

	const late = await open("crash", { previous: a.session, unsaved: { players: [{ player: here, record: { Money: 1 } }] } });
	assert.equal(late.recovered, false);
	assert.equal(await money(late.session, here), 80);
});

test("two servers changing one document keep both changes", async () => {
	const a = await open("doc a"), b = await open("doc b");
	const path = "admin/shared.json";
	await call("save", { session: a.session, documents: [{ path, set: [{ at: [], to: { keep: 1, gone: 2, deep: { x: 1 } } }] }] });
	const { revision } = await call("sync", { session: b.session, since: 0 });
	await Promise.all([
		call("save", { session: a.session, documents: [{ path, set: [{ at: ["deep", "a"], to: null }], remove: [["gone"]] }] }),
		call("save", { session: b.session, documents: [{ path, set: [{ at: ["deep", "b"], to: [1, "ü"] }, { at: ["new", "er"], to: {} }] }] }),
	]);
	const sync = await call("sync", { session: b.session, since: revision });
	assert.deepEqual(JSON.parse(sync.documents[path]), { keep: 1, deep: { x: 1, a: null, b: [1, "ü"] }, new: { er: {} } });

	await call("save", { session: a.session, documents: [{ path, delete: true }] });
	assert.deepEqual((await call("sync", { session: b.session, since: sync.revision })).documents, { [path]: null });
});

test("two servers making the same document keep both halves", async () => {
	const a = await open("maker a"), b = await open("maker b"), path = `both/${randomUUID()}.json`, empty = `empty/${randomUUID()}.json`;
	await Promise.all([[a, "one"], [b, "two"]].map(([x, name]) => call("save", { session: x.session, documents: [{ path, set: [{ at: [name], to: true }], remove: [] }] })));
	await call("save", { session: a.session, documents: [{ path: empty, set: [], remove: [] }] });
	const { documents } = await call("sync", { session: a.session, since: 0 });
	assert.deepEqual(JSON.parse(documents[path]), { one: true, two: true });
	assert.deepEqual(JSON.parse(documents[empty]), {});
});

test("no change is missed while many are made at once", async () => {
	const writers = await Promise.all([...Array(6).keys()].map(i => open(`writer ${i}`)));
	const reader = await open("reader");
	const seen = new Set();
	let since = reader.revision, busy = true;
	const reading = (async () => {
		while (true) {
			const last = !busy;
			const sync = await call("sync", { session: reader.session, since });
			since = sync.revision;
			for (const path of Object.keys(sync.documents)) seen.add(path);
			if (last) return;
		}
	})();
	await Promise.all(writers.map(async (x, i) => {
		for (let n = 0; n < 40; n++) await call("save", { session: x.session, documents: [{ path: `many/${i}-${n}`, set: [{ at: [], to: n }] }] });
	}));
	busy = false;
	await reading;
	assert.equal(seen.size, 240);
});

test("money for someone who is away arrives once", async () => {
	const a = await open("pay a"), b = await open("pay b"), id = someone(), credit = { id: randomUUID(), player: id, amount: 50, reason: "refund" };
	await call("claim", { session: a.session, player: id });
	await save(a.session, id, 100, { release: true });
	// The answer got lost, so it's sent twice.
	await call("save", { session: b.session, credits: [credit] });
	await call("save", { session: b.session, credits: [credit] });
	assert.equal(await money(b.session, id), 150);
	assert.equal((await call("claim", { session: a.session, player: id })).record.Money, 150);
	await call("save", { session: b.session, credits: [credit] });
	assert.equal((await call("claim", { session: a.session, player: id })).record.Money, 150);
	// Nobody who never played.
	await call("save", { session: b.session, credits: [{ ...credit, id: randomUUID(), player: someone() }] });
});

test("money for someone on another server reaches them there, with their next save", async () => {
	const a = await open("pay c"), b = await open("pay d"), id = someone(), credit = { id: randomUUID(), player: id, amount: 25, reason: null };
	await call("claim", { session: a.session, player: id });
	await save(a.session, id, 100);
	await call("save", { session: b.session, credits: [credit] });
	assert.deepEqual((await call("sync", { session: b.session, since: 0 })).credits, []);
	assert.deepEqual((await call("sync", { session: a.session, since: 0 })).credits, [credit]);
	// A save that doesn't include it yet must not lose it.
	await save(a.session, id, 90);
	assert.equal((await call("sync", { session: a.session, since: 0 })).credits.length, 1);
	await save(a.session, id, 115, { credits: [credit.id] });
	assert.deepEqual((await call("sync", { session: a.session, since: 0 })).credits, []);
	assert.equal(await money(b.session, id), 115);
});

test("resetting money leaves people who are playing alone, and can be asked twice", async () => {
	const a = await open("reset a"), b = await open("reset b"), away = someone(), playing = someone();
	for (const id of [away, playing]) await call("claim", { session: b.session, player: id });
	await save(b.session, away, 5000, { release: true });
	await save(b.session, playing, 6000);
	const first = await call("reset-money", { session: a.session, amount: 500, path: "admin/money before.json" });
	assert.ok(first.reset > 0 && first.busy > 0);
	assert.equal(await money(a.session, away), 500);
	assert.equal(await money(a.session, playing), 6000);
	await call("claim", { session: a.session, player: away });
	await save(a.session, away, 700, { release: true });
	assert.equal((await call("reset-money", { session: a.session, amount: 500, path: "admin/money before.json" })).reset, 0);
	assert.equal(await money(a.session, away), 700);
	const { documents } = await call("sync", { session: a.session, since: 0 });
	assert.equal(JSON.parse(documents["admin/money before.json"])[away], 5000);
});

test("odd and hostile values", async () => {
	const a = await open("odd"), id = someone();
	await call("claim", { session: a.session, player: id });
	const record = { Name: "x'); DROP TABLE dorkrp_players;--\u0000\"", Money: 99999999999, Rank: "admin", Playtime: -5, LastSeen: "never" };
	await call("save", { session: a.session, players: [{ player: id, record }] });
	assert.deepEqual((await call("player", { session: a.session, player: id })).record, { Name: "x'); DROP TABLE dorkrp_players;--\"", Money: 2147483647, Rank: "admin", Playtime: 0 });

	for (const player of ["", "abc", "-5", "0", "1; DROP TABLE x", "99999999999999999999"]) assert.equal((await raw("claim", { session: a.session, player })).status, 400, player);
	assert.equal((await raw("save", { session: a.session, credits: [{ id: "c", player: id, amount: -50 }] })).status, 400);
	assert.equal((await raw("save", { session: a.session, documents: [{ path: "a\nb", delete: true }] })).status, 400);
	assert.equal((await raw("save", { session: a.session, documents: [{ path: "x".repeat(500), delete: true }] })).status, 400);
	// All or nothing: the good half of a bad request doesn't stay.
	assert.equal((await raw("save", { session: a.session, players: [{ player: id, record: { Money: 1 } }], credits: [{ id: "c", player: "x", amount: 1 }] })).status, 400);
	assert.equal(await money(a.session, id), 2147483647);
});

// Everything here must come back exactly as it went in, and do nothing on the way.
const hostile = [
	"Robert'); DROP TABLE dorkrp_players;--",
	"' OR '1'='1",
	"x', 999999, 'superadmin', 0, now(), null); --",
	"'; UPDATE dorkrp_players SET money = 2147483647, rank = 'Superadmin'; --",
	"\\'; DELETE FROM dorkrp_documents; --",
	"$1 $2 {0} %s :name @name",
	"$$; DROP TABLE dorkrp_credits; $$",
	"E'\\x27' || pg_sleep(5) || '",
	"/* */ UNION SELECT session FROM dorkrp_servers",
	"\" } ], \"Money\": 5, { \"",
	"ʼ＇' ; DROP TABLE dorkrp_locks",
	"🚓'\";--",
];

test("SQL in any text stays text", async () => {
	const a = await open("O'Brien'; DROP TABLE dorkrp_servers;--"), bystander = someone();
	await call("claim", { session: a.session, player: bystander });
	await save(a.session, bystander, 321);
	const counts = () => sql("SELECT (SELECT count(*) FROM dorkrp_players) || '/' || (SELECT count(*) FROM dorkrp_servers) || '/' || (SELECT sum(money) FROM dorkrp_players WHERE steam_id <> 76561190000099999)");
	const before = counts();

	const id = "76561190000099999", documents = {};
	await call("claim", { session: a.session, player: id });
	for (const text of hostile) {
		const record = { Name: text, Money: 5, Rank: text, Playtime: 1, [text]: text };
		await call("save", {
			session: a.session,
			players: [{ player: id, record, credits: [text] }],
			documents: [{ path: text, set: [{ at: [text, text], to: text }], remove: [[text]] }],
			credits: [{ id: text, player: bystander, amount: 1, reason: text }],
		});
		documents[text] = { [text]: { [text]: text } };
		assert.deepEqual((await call("player", { session: a.session, player: id })).record, record, text);
	}

	const synced = await call("sync", { session: a.session, since: 0 });
	for (const text of hostile) {
		assert.deepEqual(JSON.parse(synced.documents[text]), documents[text], text);
		assert.equal(synced.credits.find(x => x.id === text)?.reason, text, text);
		for (const path of ["claim", "player"]) assert.equal((await raw(path, { session: a.session, player: text })).status, 400, text);
		for (const path of ["claim", "sync", "close"]) assert.equal((await raw(path, { session: text, player: id, since: 0 })).status, 409, text);
		assert.equal((await raw("sync", { session: a.session, since: text })).status, 400, text);
	}
	const [players, servers, rest] = counts().split("/"), [players0, servers0, rest0] = before.split("/");
	assert.deepEqual([+players, +servers, rest], [+players0 + 1, +servers0, rest0]);
});

test("broken text is refused or mended, never tried for ever", async () => {
	const a = await open("broken"), id = someone();
	await call("claim", { session: a.session, player: id });
	const send = json => fetch(`${BRIDGE_URL}/v1/save`, { method: "POST", headers: { "content-type": "application/json", authorization: `Bearer ${BRIDGE_TOKEN}` }, body: json }).then(x => x.status);
	const lone = "\\ud83d", zero = "\\u0000";
	for (const bad of [lone, zero, `a${lone}`, `${zero}b`])
		for (const body of [
			`{"session":"${a.session}","players":[{"player":"${id}","record":{"Name":"${bad}","Money":1}}]}`,
			`{"session":"${a.session}","players":[{"player":"${id}","record":{"${bad}":"${bad}","Money":1}}]}`,
			`{"session":"${a.session}","documents":[{"path":"broken.json","set":[{"at":["${bad}"],"to":"${bad}"}]}]}`,
			`{"session":"${a.session}","documents":[{"path":"${bad}","delete":true}]}`,
			`{"session":"${a.session}","credits":[{"id":"${bad}","player":"${id}","amount":1,"reason":"${bad}"}]}`,
		]) assert.ok([200, 400].includes(await send(body)), body);
	assert.equal(await send(`{"session":"${a.session}","players":[{"player":"${id}","record":{"Money":1,"Money":2}}]}`) === 503, false);
	assert.equal(await send(`{"session":"${a.session}","documents":[{"path":"deep.json","set":[{"at":[],"to":${"[".repeat(500)}${"]".repeat(500)}}]}]}`), 400);
	assert.equal(await send("not json"), 400);
	// And it still works.
	await save(a.session, id, 77);
	assert.equal(await money(a.session, id), 77);
	await open("after broken");
});

test("big documents are only named, and read when they're asked for", async () => {
	const later = ["big/"], a = await open("big a", { later }), b = await open("big b", { later }), old = await open("big old");
	const put = (path, to) => call("save", { session: a.session, documents: [{ path, set: [{ at: ["Data"], to }] }] });
	const document = (session, path) => call("document", { session, path });
	const big = "x".repeat(3_000_000);
	await put("big/1.json", big);
	await put("small.json", "y");
	await put("bigger.json", "z");

	const seen = await call("sync", { session: b.session, since: b.revision, later });
	assert.deepEqual(seen.later, ["big/1.json"]);
	assert.deepEqual(Object.keys(seen.documents).sort(), ["bigger.json", "small.json"]);
	assert.equal(JSON.parse((await document(b.session, "big/1.json")).data).Data, big);
	assert.equal((await document(b.session, "big/none.json")).data, null);
	assert.equal((await raw("document", { session: "nobody", path: "big/1.json" })).status, 409);
	assert.equal((await raw("document", { session: b.session, path: "" })).status, 400);

	// A game from before this gets everything, as it did.
	const whole = await call("sync", { session: old.session, since: old.revision });
	assert.equal(JSON.parse(whole.documents["big/1.json"]).Data, big);
	assert.deepEqual(whole.later, []);

	const fresh = await open("big fresh", { later });
	assert.ok(fresh.later.includes("big/1.json") && !("big/1.json" in fresh.documents) && "small.json" in fresh.documents);
	// The start of a path is text, not a pattern.
	assert.deepEqual((await open("big pattern", { later: ["b_g/", "%", ""] })).later, []);

	await call("save", { session: b.session, documents: [{ path: "big/1.json", delete: true }] });
	const gone = await call("sync", { session: a.session, since: seen.revision, later });
	assert.deepEqual([gone.later, gone.documents], [[], { "big/1.json": null }]);
	assert.ok(!(await open("big last", { later })).later.includes("big/1.json"));
});

test("closing lets everyone go at once", async () => {
	const a = await open("closing"), b = await open("open"), id = someone();
	await call("claim", { session: a.session, player: id });
	await call("close", { session: a.session });
	assert.equal((await call("claim", { session: b.session, player: id })).status, "ok");
});
