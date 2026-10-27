# UI Style Guide

Use the shared styles and theme colors when adding UI. This keeps screens consistent and lets the app follow the Windows light or dark theme. Avoid adding one-off hex colors to page XAML.

## Ready-to-use styles

| Style | Use it for | What it provides |
|---|---|---|
| `Label` (implicit) | Most text | Theme-aware text color, transparent background, Open Sans, and a 14 pt base size. |
| `MutedLabelStyle` | Supporting text, hints, captions | The base label style with a softer gray-green text color. |
| `AccentLabelStyle` | Small section labels or brand highlights | The base label style with the theme's green accent and semibold text. |
| `Button` (implicit) | Standard actions | Green background, readable theme-aware text, semibold type, padding, rounded corners, and pressed/disabled states. |
| `ContentPage` (implicit) | Every page | Theme-aware app background. |
| `Shell` (implicit) | App navigation | Theme-aware navigation colors and no navigation bar shadow. |

“Implicit” means MAUI applies the style automatically to controls of that type. For example, a regular `<Button>` gets the shared button style without a `Style` attribute.

## Examples

A normal label uses the implicit style:

```xml
<Label Text="Make time for what matters." />
```

Use muted text for supporting copy:

```xml
<Label Text="A little progress still counts."
       Style="{StaticResource MutedLabelStyle}" />
```

Use green for a short heading or highlight:

```xml
<Label Text="TODAY"
       Style="{StaticResource AccentLabelStyle}"
       CharacterSpacing="2" />
```

A button automatically uses the standard action style:

```xml
<Button Text="Start session"
        Clicked="OnStartClicked" />
```

## Theme color options

The theme dictionaries use paired semantic color names. Choose the matching Light and Dark colors through `AppThemeBinding` when a control needs a color beyond the ready-made styles.

| Purpose | Light theme | Dark theme |
|---|---|---|
| Main text | `LightTextColor` `#1F2937` | `DarkTextColor` `#F3F4F6` |
| Primary green, including buttons | `LightPrimaryColor` `#047857` | `DarkPrimaryColor` `#34D399` |
| Text on primary green | `LightOnPrimary` `#FFFFFF` | `DarkOnPrimary` `#064E3B` |
| Soft green highlight | `LightPrimaryContainer` `#D1FAE5` | `DarkPrimaryContainer` `#065F46` |
| Text on soft green highlight | `LightOnPrimaryContainer` `#065F46` | `DarkOnPrimaryContainer` `#A7F3D0` |
| Brighter green accent | `LightSecondaryColor` `#10B981` | `DarkSecondaryColor` `#6EE7B7` |
| Page background | `LightBackgroundColor` `#F7FBF8` | `DarkBackgroundColor` `#111827` |
| Surface, such as a card | `LightSurfaceColor` `#FFFFFF` | `DarkSurfaceColor` `#1F2937` |
| Subtle fill | `LightTertiaryColor` `#E8F3ED` | `DarkTertiaryColor` `#374151` |
| Muted text | `LightMutedTextColor` `#64748B` | `DarkMutedTextColor` `#9CA3AF` |
| Border | `LightBorderColor` `#D1E4D8` | `DarkBorderColor` `#374151` |

Example of using a theme color directly:

```xml
<BoxView Color="{AppThemeBinding Light={StaticResource LightSecondaryColor}, Dark={StaticResource DarkSecondaryColor}}" />
```

## When a new color is needed

If a feature needs a color that doesn't fit these roles, add a named Light and Dark color pair to `LightTheme.xaml` and `DarkTheme.xaml`, then consume the pair with `AppThemeBinding` in `Styles.xaml` or the relevant component. Prefer names that describe the job of the color, such as `SuccessColor` or `WarningColor`, over names based on its appearance. Keep the pair only if a real UI need calls for it.

## Where the styles live

- `Styles.xaml` contains shared control styles.
- `LightTheme.xaml` and `DarkTheme.xaml` contain the paired colors.
- `App.xaml` merges both theme dictionaries and the shared styles. MAUI selects the Light or Dark values based on the system theme.

A good default is: use an existing style first, use an existing semantic color second, and add a new theme color pair only when the feature needs a distinct visual meaning.
