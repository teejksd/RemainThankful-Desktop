# RemainThankful-Desktop

Home opens a searchable room directory unless you have enabled reopening the last channel. Follow rooms to keep them in Following on this device. Select Preview for a short muted video from one public live room at a time. Some streams have no preview. Opening a preview connects a separate guest viewer and can affect the viewer count. Choose Show original list for the site's room management controls.

<img src="icon.png" width="100" alt="Remain Thankful">

**[Download Preview 14 for Windows x64](https://github.com/teejksd/RemainThankful-Desktop/releases/tag/v0.14.0-preview)** · [All releases](https://github.com/teejksd/RemainThankful-Desktop/releases)

Choose the installer for Start menu integration, or extract the entire portable ZIP and open **RemainThankful.exe**. Close previous versions first. Windows Authenticode signing is not included. The built-in updater checks a separate publisher signature.

**Upgrading from Preview 8 or earlier?** Install Preview 14 manually once. It fixes the GitHub TLS connection used by the updater.

![Handwritten logo reveal](Logo-startup.gif)

![Preview 14 toolbar](Toolbar.png)

## Watch and listen

| Shortcut | Action |
| --- | --- |
| Ctrl+T | Toggle theatre mode. Drag the chat divider or double-click it to reset. |
| Ctrl+D | Dim the chat until you hover over it or start typing. |
| Ctrl+P | Switch between the full window and an always-on-top mini player. |
| Ctrl+Shift+P | Open or close the compact audio player. |
| Ctrl+M | Mute or unmute. |
| Esc | Exit mini or theatre mode. |

**♥ Thanks** highlights the site’s own Thank button. Hover over a name and use the profile card to send a thank. Ctrl+Shift+Y focuses a single available Thank button. Checkmarks reflect cards you have seen in this room while the mode is active. No thanks are sent automatically.

**♫ Player** opens an always-on-top audio window with artwork, live status, play/pause, mute and volume. Use **Return** or **Esc** to restore the full window and your previous video quality.

![Audio player with the Orchid palette](AudioPlayer.png)

**Audio only** uses the site's lower-data stream. Select **Video** to restore the picture. The website handles playback, media keys, sign-in and chat.

## Make it yours

Open **Settings → Themes**. Choose Lounge for a horizontal room strip, Console for left-side chat, or Journal for chat below the player. Layouts adapt to desktop windows wider than 980 CSS pixels. Pick Harbor, OLED black, Orchid, Parchment or Cobalt as a starting point. Click a swatch or enter a six-digit hex color to customize the page, panels, text, accent, title bar, chat, buttons and secondary text. Preview your changes directly on the website inside the app. Save keeps your palette and Cancel restores your previous colors. To return to the original site, select **Settings → Player → Follow website**.

Click the startup animation to skip it, or turn it off in **Settings → Player**.

![Custom color editor](ThemeSettings.png)

<img src="PlayerSettings.png" width="420" alt="Player settings with theme, accent, chat text size and last channel options"> <img src="WindowsSettings.png" width="420" alt="Optional Windows shortcuts, startup, tray and update settings">

- Enable **Discord** to share the current channel, time in the room and a Watch Now button. Performer names and available profile pictures are optional. Privacy mode hides names and pictures and links to the homepage.
- Add comma-separated performer names in **Settings → Discord & alerts**. Windows alerts depend on the live room list and only work while the app is running.
- Enable optional global shortcuts for mute (Ctrl+Alt+M), mini player (Ctrl+Alt+P) and restore (Ctrl+Alt+R).
- Installed copies check GitHub at launch and automatically download newer installers by default. Portable copies keep their opt-in settings. Change either option in **Settings → Windows**. The app verifies the SHA-256 digest and publisher signature. Installed copies apply updates when you close the player or choose Exit from the tray. You can turn that off under Settings → Windows.

![Discord privacy and notifications](DiscordSettings.png)

## Requirements and source

Windows 10 or 11 x64, internet, .NET Framework 4.8 and [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/). See [BUILD.txt](BUILD.txt) for build instructions and [README.txt](README.txt) for settings and privacy details.

This is an unofficial desktop player for [Remain Thankful](https://remainthankful.com/). The site's [terms](https://remainthankful.com/terms) apply.

Preview 14 adds Casino to the toolbar. Play slots, blackjack or roulette beside the stream. You start with 1,000 play chips and can refill for free when you run out. Chips are saved on this PC, have no cash value and are not connected to your website account. Home and Open DAW appear first. Hover over a supported live room for about half a second to preview, or use Preview to start manually. Hover previews make a muted guest connection and stop when you leave the card. Room artwork supplies the background colors when available.
