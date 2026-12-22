---
icon: lucide/palette
description: Models, colours, light and sound.
---

# Looks and sound

Models, colours, light and sound.

## Sfx

*class (static)*

The game's own recordings, in Assets/sounds. Where they came from is in THIRD\_PARTY.md.

**Methods**

| | |
|---|---|
| <code>SoundHandle At(string name, Vector3 position, float volume = 1, float pitch = 1, float distance = 1500)</code> | Only on this machine, from a place in the world. Null if there's nothing to hear it. name: Like "doors/shutter\_shut". |
| <code>SoundHandle Everywhere(string name, float volume = 1)</code> | Only on this machine, and as loud wherever you stand. |


## ModelPaint

*class (static)*

Changes one material of a model, and leaves the others as they are. Here because addons can't get at ModelRenderer.Materials themselves.

**Methods**

| | |
|---|---|
| <code>void Slot(ModelRenderer renderer, int slot, Material material)</code> | Draws a slot with another material. The slots are in the order of Model.Materials. Null puts its own back. Set the model first. |
| <code>void Hide(ModelRenderer renderer, int slot)</code> | Doesn't draw a slot at all, like a pot that comes with a plant. |


## LateModel

*class (static)*

Cloud models can turn up a moment after play starts. Until then a model is a placeholder with another size, so whatever was measured from it has to be measured again.

**Methods**

| | |
|---|---|
| <code>void Fit(GameObject owner, Model model, Action fit)</code> | Run fit now, and once more when the real model is there if it isn't yet. |


## MapLights

*class (static)*

Puts right lighting mistakes in a map that cost time and can't be seen.

**Methods**

| | |
|---|---|
| <code>void MergeSuns(MapInstance map)</code> | Every peer, once the map is there. rp\_downtown has its sun twice, in the same place: two lots of sun shadows every frame, for the look of one. Leaves one sun with the light of both, which looks the same. |


## CloudModels

*class (static)*

Models from sbox.game by their name, such as "facepunch.can\_small". They have to be downloaded first, so ask for yours in OnStart of your addon, and it's there by the time somebody needs it.

**Methods**

| | |
|---|---|
| <code>Model Get(string package)</code> | Any peer. The model, or null while it's still downloading. Ask again later. |
| <code>Model OrBox(string package)</code> | Any peer. The model, or a plain box while it's still downloading. |
| <code>CloudModel Show(GameObject parent, string package, Vector3 position, Angles angles, float length = 0)</code> | Any peer. Puts a model on something, as soon as it's there. Only on this computer, so do it on every one: in OnStart of your RpEntity. With a length it's made that many inches long, whatever size its maker gave it. |


## CloudModel

*class* based on <code>Component</code>

Shows a model from sbox.game once it's there. Made by Show.

**Values**

| | |
|---|---|
| <code>string Package { get; }</code> |  |
| <code>ModelRenderer Renderer { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>void Change(string package, float length = 0)</code> | Show another one. |


## EconomyModels

*class (static)*

Models for economy items, and a way to build the ones nobody has published out of boxes.

**Values**

| | |
|---|---|
| <code>Model Box { get; }</code> |  |
| <code>Model Cash { get; }</code> |  |
| <code>Model Microwave { get; }</code> |  |
| <code>Model ToolBox { get; }</code> |  |
| <code>Model PaintCan { get; }</code> |  |
| <code>Model Tin { get; }</code> |  |
| <code>Model SmallTin { get; }</code> |  |
| <code>Model Bottle { get; }</code> |  |
| <code>Model Burger { get; }</code> |  |
| <code>Model Pizza { get; }</code> |  |
| <code>Model Banana { get; }</code> |  |
| <code>Model Apple { get; }</code> |  |
| <code>Model Orange { get; }</code> |  |
| <code>Model Cookies { get; }</code> |  |
| <code>Model Cereal { get; }</code> |  |
| <code>Model Chocolate { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>T Block&lt;T&gt;(string title, Vector3 size, Color tint, float mass)</code> | One box, size units big. |
| <code>T Frame&lt;T&gt;(string title, Vector3 size, float mass)</code> | An empty body with a box collider sitting on its origin. Fill it with Part and Prop. |
| <code>ModelRenderer Part(RpEntity entity, string name, Vector3 center, Vector3 size, string color, GameObject parent = null)</code> | A tinted box on a frame. center is local. |
| <code>ModelRenderer Prop(RpEntity entity, string name, Model model, Vector3 position, float scale = 1, float yaw = 0, Color? tint = null)</code> | A model on a frame, for looks only. |
| <code>ModelRenderer Own(RpEntity entity, string name, string model, Vector3 position = default(Vector3), Color? tint = null)</code> | One of our own models on a frame, from build/economy. Its parts are made to go together at these places. |
| <code>void Solid(RpEntity entity, Vector3 center, Vector3 size)</code> | Another box of a frame that things bump into. |
| <code>SpotLight WorkLight(GameObject lamp, Color colour)</code> | A small light that only this machine has, shining where lamp points. |
| <code>TextRenderer Text(RpEntity entity, string name, Vector3 position, string text, float scale, string color = "#eceff3")</code> | Writing on an item. Faces forward (+x) from position. |
| <code>void SetText(TextRenderer label, string text)</code> | Change the words without touching the style. |


## EconomyFx

*class (static)*

Sparks, smoke, fire, bangs and noises.

**Values**

| | |
|---|---|
| <code>const string Coins</code> | <code>sounds/kenney/ui/ui.upvote.sound</code> |
| <code>const string Clunk</code> | <code>sounds/impacts/melee/impact-melee-metal.sound</code> |
| <code>const string Rustle</code> | <code>sounds/impacts/melee/impact-melee-cloth.sound</code> |
| <code>const string Ding</code> | <code>sounds/kenney/ui/ui.favourite.sound</code> |
| <code>const string Smash</code> | <code>sounds/impacts/bullets/impact-bullet-metal.sound</code> |

**Methods**

| | |
|---|---|
| <code>void Sound(string path, Vector3 position, float volume = 1, float pitch = 1)</code> | Host only. Everyone nearby hears it. |
| <code>void LocalSound(string path, Vector3 position, float volume = 1, float pitch = 1)</code> | Only on this machine. |
| <code>void LocalSparks(Vector3 position)</code> | Only on this machine. A short burst of sparks. |
| <code>GameObject LocalFire(GameObject target)</code> | Only on this machine. Sets an object alight for looks; the host does the damage. Destroy the result to put it out. |
| <code>GameObject LocalSmoke(GameObject target, Vector3 offset)</code> | Only on this machine. Grey smoke rising from an object. Destroy the result to stop it. |
| <code>GameObject LocalSteam(GameObject target, Vector3 offset)</code> | Only on this machine. Wisps of steam, no bigger than a hand. Destroy the result to stop it. |
| <code>void Explode(Vector3 position, float radius, float damage, GameObject source = null, GameObject attacker = null)</code> | Host only. A blast that hurts players and breaks things around it. |


## WorldPanelCull

*class* based on <code>GameObjectSystem&lt;WorldPanelCull&gt;</code>

Sleeps local-only WorldPanel faces that are behind the camera or too far to read. Only register faces created locally with NotNetworked.

**Methods**

| | |
|---|---|
| <code>WorldPanelCull(Scene scene)</code> |  |
| <code>static void Watch(GameObject face, float range = 1600)</code> |  |
