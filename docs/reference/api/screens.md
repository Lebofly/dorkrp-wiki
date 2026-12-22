---
icon: lucide/app-window
description: Making screens in code.
---

# Pages, windows and HUD

Making screens in code.

## MenuPage

*class* based on <code>Panel</code>, <code>IMenuTab</code>

A page of the TAB menu that's made in code. See UiPart for what can be on it.

**You can override**

| | |
|---|---|
| <code>protected void Build(UiPart page)</code> | What's on the page now. Runs a few times a second while it's in view. |
| <code>protected string[] Tabs { get; }</code> | Names for tabs along the top, or null for none. Tab is the one that's open. |
| <code>string WhyNot { get; }</code> | A few words on why this page can't be used right now, or null. |
| <code>void OnMenuOpened()</code> | The menu opened, on whichever page. |

**Values**

| | |
|---|---|
| <code>protected string Tab { get; }</code> | Empty when the page has no tabs. Normally <code>""</code>. |

**Methods**

| | |
|---|---|
| <code>protected MenuPage()</code> |  |
| <code>protected void Redraw()</code> | Draw it again now instead of in a moment. |


## MenuWindow

*class* based on <code>HudMenu</code>

A window in the middle of the screen that's made in code. It frees the mouse, and closes on Escape and when somebody clicks beside it. Give it [HudPanel( Order = 105 )], and open it on a player's own computer with MenuWindow.Show&lt;MyWindow&gt;() . See UiPart for what can be in it.

**You can override**

| | |
|---|---|
| <code>protected string Title { get; }</code> |  |
| <code>protected float Width { get; }</code> | In pixels of a screen that's 1080 high. It's as high as what's in it. |
| <code>protected void Build(UiPart window)</code> | What's in it now. Runs a few times a second while it's open. |

**Methods**

| | |
|---|---|
| <code>protected MenuWindow()</code> |  |
| <code>protected void Redraw()</code> | Draw it again now instead of in a moment. |
| <code>static T Show&lt;T&gt;()</code> | Open it for whoever sits at this computer. Gives the window, or null when there's none. |


## HudBox

*class* based on <code>Panel</code>

A small box on the screen while playing, that's made in code. It goes away when a big menu opens. Give it [HudPanel]. See UiPart for what can be in it.

**You can override**

| | |
|---|---|
| <code>protected bool IsShown { get; }</code> | Whether it's there right now. Asked all the time, so keep it short. |
| <code>protected HudPlace Place { get; }</code> |  |
| <code>protected void Build(UiPart box)</code> | What's in it now. Runs a few times a second while it's there. |

**Methods**

| | |
|---|---|
| <code>protected HudBox()</code> |  |
| <code>protected void Redraw()</code> | Draw it again now instead of in a moment. |


## HudPlace

*enum*

Where a HudBox goes. Boxes in the same place make room for each other.

Values: <code>Right</code>, <code>TopRight</code>, <code>Left</code>, <code>Bottom</code>

## PageSection

*class* based on <code>Panel</code>

Something extra at the bottom of a page of the TAB menu that's already there. See PageSectionAttribute, and UiPart for what can be in it.

**You can override**

| | |
|---|---|
| <code>protected bool IsShown { get; }</code> | Whether it's there right now. |
| <code>protected void Build(UiPart section)</code> | What's in it now. Runs a few times a second while the page is in view. |

**Methods**

| | |
|---|---|
| <code>protected PageSection()</code> |  |
| <code>protected void Redraw()</code> | Draw it again now instead of in a moment. |


## PageSectionAttribute

*class* based on <code>Attribute</code>

Put on a PageSection to have it at the bottom of a page of the TAB menu, with the title of that page: "Players", "Jobs", "Shop". The page can be one of the game's or of another addon.

**Values**

| | |
|---|---|
| <code>string Page { get; }</code> |  |
| <code>int Order</code> | Lowest is first. |

**Methods**

| | |
|---|---|
| <code>PageSectionAttribute(string page)</code> |  |


## MenuTabAttribute

*class* based on <code>Attribute</code>

Put on a Panel class to add it to the Tab menu. The panel is made once and only runs while it's the tab in view. Implement IMenuTab as well to say when it can't be used or to know when it's opened. The menu gives the page its room and the class "tab-page" (a plain column). A page draws its own "tabbar" and "toolbar" and then either "scroll page", or "menu-body" with a "sidebar" in it. "toolbar foot" goes at the bottom. Don't put a class on the page's own root: it would replace "tab-page".

**Values**

| | |
|---|---|
| <code>string Title { get; }</code> |  |
| <code>string Icon { get; }</code> | Material icon. |
| <code>int Order</code> | Lowest is at the top and opens first by default. Ours go up in tens from 10. |
| <code>string Group</code> | Heading it's listed under, or null. Tabs of one group need orders next to each other. With Activities it isn't in the list: it gets a tile on the Activities page instead. |
| <code>string About</code> | A few words on what it's for, on its tile on the Activities page. |
| <code>string Picture</code> | A white .svg for its tile on the Activities page, for when no Material icon looks like it. |
| <code>Rank MinRank</code> | Normally <code>Rank.User</code>. |
| <code>string Power</code> | One of Powers: a rank can be given or refused the page by it, whatever its level. |
| <code>string Shortcut</code> | Input action that opens the menu on this tab, and closes it again. |
| <code>bool Wide</code> | Takes the player's own column as well. |
| <code>const string Activities</code> | The Group of things to do, such as fishing. See ActivitiesTab. <code>Activities</code> |

**Methods**

| | |
|---|---|
| <code>MenuTabAttribute(string title, string icon)</code> |  |


## IMenuTab

*interface*

**To fill in**

| | |
|---|---|
| <code>string WhyNot { get; }</code> | A few words on why this can't be used right now, or null. Shown under the tab's name. |
| <code>void OnMenuOpened()</code> | The menu opened, on whichever tab. |
| <code>bool OnPicked()</code> | The tab was picked. False means it opened something else and the menu should close. |


## HudPanelAttribute

*class* based on <code>Attribute</code>

Put on a Panel class to have the HUD create it for the local player. Higher order draws on top.

**Values**

| | |
|---|---|
| <code>int Order</code> |  |


## UiPart

*class*

Something on the screen that's easy to make from code, in the looks of the game. Addons get one in the Build method of a MenuPage, MenuWindow, HudBox, PageSection or PhonePage: Build runs a few times a second while it's in view. Say what should be there now, as if nothing was there yet: only what's different is changed. Everything here gives back the part it made, to put more in or to change how it looks.

**Methods**

| | |
|---|---|
| <code>UiPart Title(string text)</code> | A heading with a line under it. |
| <code>UiPart Text(string text)</code> | Plain text. It goes on to the next line when it doesn't fit. |
| <code>UiPart Big(string text)</code> | Big text. |
| <code>UiPart Note(string text)</code> | Small, for explaining something. |
| <code>UiPart Empty(string text)</code> | In the middle, for when there's nothing to show. |
| <code>UiPart Tag(string text)</code> | A few words in a small block: "Wanted". |
| <code>UiPart Fact(string value, string what)</code> | Something worth knowing, with what it is under it: "12", "cups sold". |
| <code>UiPart Icon(string icon)</code> | The name of a Material icon, like "local\_drink". |
| <code>UiPart Picture(string source, float size = 48)</code> | "thumb:facepunch.apple" is what something on sbox.game looks like, "avatar:" and a SteamId is somebody's picture. Also a web address. |
| <code>UiPart Row()</code> | Things next to each other. |
| <code>UiPart Column()</code> | Things under each other. |
| <code>UiPart Grid()</code> | Things next to each other, going on to the next row when it's full. For facts and cards. |
| <code>UiPart Card()</code> | A block with things under each other. |
| <code>UiPart Space()</code> | Empty room that pushes what comes after it to the other side of a row. |
| <code>UiPart Line(string name, string detail = "", string icon = "")</code> | One line of a list. What you put in it goes on the right. icon is a Material icon, or a picture like for Picture. |
| <code>UiPart Bar(float part, string text = "")</code> | How far something is. part goes from 0 to 1. |
| <code>UiPart Button(string text, Action pressed, string icon = "")</code> |  |
| <code>UiPart SureButton(string text, Action pressed, string ask = "Click again to confirm")</code> | A button that asks for a second press, for what can't be taken back. |
| <code>bool Toggle(string text, bool start = false)</code> | On or off. Gives what it is now: if ( page.Toggle( "Only mine" ) ) ... |
| <code>string Choose(string[] options)</code> | A few things to choose from. Gives the one that's chosen. The first one is to start with. |
| <code>int Number(string text, int start, int least, int most, int step = 1)</code> | A number with a minus and a plus. Gives what it is now. |
| <code>string Field(string name, string hint = "", int longest = 200)</code> | Something to type in. Gives what's in it now. name is to tell it from others, hint is shown while it's empty. |
| <code>void SetField(string name, string text)</code> | Put something else in a Field, or empty it. |
| <code>RpPlayer PickPlayer(string name, string hint = "Choose a player")</code> | A list of everybody else to pick one from. Null while nobody is picked. |
| <code>UiPart Color(Color color)</code> | Of the letters, or of how far a bar is. |
| <code>UiPart Background(Color color)</code> |  |
| <code>UiPart Width(float pixels)</code> | In pixels of a screen that's 1080 high. |
| <code>UiPart Height(float pixels)</code> | In pixels of a screen that's 1080 high. |
| <code>UiPart Grow()</code> | Take the room that's left. |
| <code>UiPart Small()</code> |  |
| <code>UiPart Center()</code> | What's in a card or column goes in the middle. |
| <code>UiPart Main()</code> | A button that stands out: the one to press. |
| <code>UiPart Good()</code> | Green. |
| <code>UiPart Bad()</code> | Red. |
| <code>UiPart Off(bool off = true)</code> | Grey, and it can't be pressed. |
| <code>UiPart Tip(string text)</code> | Said when the mouse is on it. |
| <code>UiPart OnPress(Action pressed)</code> | Do something when it's pressed, for what isn't a button: a card, a line, a picture. |
| <code>UiPart Class(string name)</code> | A class of your own stylesheet. |


## UiView

*class* based on <code>Panel</code>

Shows what a Build method says should be there. See UiPart.

**Methods**

| | |
|---|---|
| <code>UiView()</code> |  |
| <code>void Redraw()</code> | Ask again now instead of in a moment. |
| <code>void Run(Action&lt;UiPart&gt; build)</code> | Call this every frame. |


## HudMenu

*class* based on <code>Panel</code>, <code>ICursorPanel</code>, <code>IHudInput</code>

A menu that takes the mouse. Toggled by an input action; only one is open at a time. With CanHold a tap leaves it up, and holding the key shows it until it's let go.

**You can override**

| | |
|---|---|
| <code>protected string ToggleAction { get; }</code> | Input action that toggles this, or null. |
| <code>protected bool CanOpen { get; }</code> |  |
| <code>string WhyNot { get; }</code> | A few words on why it can't be used right now, "You're in jail", or null. |
| <code>protected bool CanHold { get; }</code> | Holding the key is a look: the menu goes again when it's let go. |
| <code>protected bool ClickKeepsOpen { get; }</code> | Clicking in it while the key is held keeps it up afterwards. Typing always does. |
| <code>bool HidesHud { get; }</code> | The HUD's own boxes (class "hud-part") are out of sight while this is open. |
| <code>bool ShowsChat { get; }</code> | New chat lines can be read beside it. For a menu that leaves the left of the screen free. |
| <code>bool BlocksMovement { get; }</code> | The player can't walk while this is up. Typing always stops them. |
| <code>protected void OnOpened()</code> |  |
| <code>protected void OnClosed()</code> |  |
| <code>void OnHudInput()</code> |  |

**Values**

| | |
|---|---|
| <code>bool IsOpen { get; }</code> |  |
| <code>bool WantsCursor { get; }</code> |  |
| <code>bool IsHeld { get; }</code> | Open only because the key is down. |
| <code>bool IsPinned { get; }</code> | Stays up after the key is let go, and clicking beside it doesn't close it. Forgotten when it closes. |

**Methods**

| | |
|---|---|
| <code>protected HudMenu()</code> |  |
| <code>void Open()</code> |  |
| <code>void Close()</code> |  |
| <code>void TogglePin()</code> |  |
| <code>protected void KeepOpen()</code> | Something was used in it: letting go of the key leaves it up. |


## HudHost

*class* based on <code>PanelComponent</code>

Root of all screen UI. Finds every [HudPanel] class. Lives in main.scene next to a ScreenPanel.

**Values**

| | |
|---|---|
| <code>static HudHost Current { get; }</code> |  |
| <code>static bool WantsCursor { get; }</code> |  |
| <code>static bool BlocksMovement { get; }</code> | Walking should stop: the cursor is out, and not just for a menu that's held or pinned while the player walks on. Attacks go by WantsCursor, so they stay off either way. |
| <code>static HudMenu OpenMenu { get; }</code> | The menu that's up, or null. |
| <code>static bool IsTyping { get; }</code> | The player is typing into a text box, so letter keys are not for the game. |

**Methods**

| | |
|---|---|
| <code>static T Get&lt;T&gt;()</code> | The HUD's instance of a panel type. |
| <code>static HudMenu GetMenu(string className)</code> | A menu by class name, for one that another module may or may not have. |
| <code>static bool CursorTaken(Panel except = null)</code> | Another panel (a menu, the chat) has the cursor right now. Asks the panels, so it's never a frame late. |
| <code>static void CloseMenus(HudMenu except = null)</code> | Close every menu except one, so only one window is up at a time. |


## ICursorPanel

*interface*

Implement on a HUD panel that needs the mouse (menus, votes). The host frees the cursor while any is open.

**To fill in**

| | |
|---|---|
| <code>bool WantsCursor { get; }</code> |  |
| <code>void Close()</code> | Escape was pressed while this was open. |


## IHudInput

*interface*

A HUD panel that reads input. Called once a frame from the scene update, also while the panel is hidden.

**To fill in**

| | |
|---|---|
| <code>void OnHudInput()</code> |  |


## GameMenu

*class* based on <code>HudMenu</code>

Tab returns to the last page, starting on Players. A tap leaves it up, holding shows it until the key is let go. Every [MenuTab] panel gets an entry down the left side. The column on the right is the player's own.

**Values**

| | |
|---|---|
| <code>IEnumerable&lt;Tab&gt; Tabs { get; }</code> |  |
| <code>Tab Active { get; }</code> |  |

**Methods**

| | |
|---|---|
| <code>GameMenu()</code> |  |
| <code>static void CloseMenu()</code> | Close it, from a page that's done. |
| <code>static void Show&lt;T&gt;()</code> | Open the menu on a page, or switch to it. |
| <code>void Show(Tab tab)</code> | Open the menu on a tab, or switch to it. Says why when the tab can't be used. |


## Ui

*class (static)*

Small helpers shared by the panels.

**Methods**

| | |
|---|---|
| <code>int Tick(float perSecond)</code> | Changes this many times a second. Put it in a BuildHash to refresh at that rate. |
| <code>bool GetBoolPreference(string name, bool fallback)</code> | Read a local on/off preference. Use an addon-qualified name such as "mining.orders". |
| <code>void SetBoolPreference(string name, bool value)</code> | Save a local on/off preference. Addon scripts can't call CookieContainer directly. |
| <code>string Css(string color, string fallback = "#dbe1df")</code> | A colour that came from somewhere else, made safe to put in a style attribute. |
| <code>string Css(Color color)</code> |  |
| <code>string Enamel(Color color)</code> | A colour as an enamelled sign, for a style attribute: its background and text. Warm colours get black letters like a warning sign, everything else is darkened until white letters are easy to read on it. |
| <code>string Key(string action)</code> | The key bound to an action, for prompts. |
| <code>string Clock(float seconds)</code> | "1:05". |
| <code>string Percent(float value, float max)</code> |  |
| <code>void Run(string command, params object[] args)</code> | Run a command. Arguments are joined with spaces; wrap one in Quote to keep it together. |
| <code>string Quote(string text)</code> | One argument that may contain spaces. |
| <code>bool Can(string command)</code> | The command exists and our rank may use it. The server has the last word. |
| <code>string HeardBy(HearingResult heard)</code> | "Heard by Ana, Sam +3", or null when there's nothing to say. |
| <code>bool Matches(string search, params string[] fields)</code> | Every word of the search is somewhere in the fields. |


## UiTheme

*class (static)*

The owner's colours for the menus and the HUD, over the ones in Theme.scss. Stylesheets can't look a colour up while the game runs, so this finds every use of a palette colour in the loaded sheets and puts the owner's in its place. That includes the sheets of addons. The phone has colours of its own, and so does what stands in the city.

**Values**

| | |
|---|---|
| <code>const string Accent</code> | <code>accent</code> |
| <code>const string Menu</code> | <code>menu</code> |
| <code>const string Text</code> | <code>text</code> |
| <code>const string Hud</code> | <code>hud</code> |
| <code>const string HudText</code> | <code>hudtext</code> |
| <code>const string Mark</code> | <code>mark</code> |
| <code>ThemeColour[] Colours</code> |  |
| <code>ThemePart[] Parts</code> |  |
| <code>ThemePreset[] Presets</code> |  |

**Methods**

| | |
|---|---|
| <code>Color Get(string id)</code> | A colour as it is now, for something that isn't drawn with a stylesheet: UiTheme.Get( UiTheme.Accent ). |
| <code>Color Read(Dictionary&lt;string, string&gt; theme, string id)</code> | The colour in these settings, or how it comes. |
| <code>Dictionary&lt;string, string&gt; Clean(Dictionary&lt;string, string&gt; theme)</code> | Only colours that exist and differ from how they come, always in the same order. |
| <code>List&lt;string&gt; CleanParts(List&lt;string&gt; parts)</code> |  |
| <code>float Contrast(Color a, Color b)</code> | How well one colour reads on another: 1 is not at all, 21 is black on white. Below 4.5 is hard work. |


## PictureLoader

*class (static)*

Loads a big picture without the game standing still for it. Texture.Load unpacks a .png right where it's called, which takes some 35 milliseconds for one that fills a screen. This does that part on another thread. It's here and not in an addon because scripts can't run anything on another thread.

**Methods**

| | |
|---|---|
| <code>Task&lt;Texture&gt; Load(string path)</code> | The picture, or null when there's none or it's broken. Keep what you get: Texture.Load doesn't know about it, and would load the same file again. |


## Pictures

*class (static)*

Weapons and shop items use package thumbnails, model thumbnails or local portraits. Content can Add its own. Items without a picture show their icon.

**Methods**

| | |
|---|---|
| <code>void Add(string id, string package)</code> | Show the picture of this cloud package for a weapon or shop item. A path is a picture of your own: "/ui/items/safe.png". |
| <code>string Of(string id)</code> | What to load for a weapon or shop item, or null when there's only its icon. |
| <code>string Of(BuyDef item)</code> | A gun in the shop looks like the gun, and so does a crate of them that has no picture of its own. |
