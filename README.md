# AndroidApp

Petite application Android de base en C# avec .NET MAUI (Visual Studio 2022).

## Prérequis

- Visual Studio 2022 (édition Community ou supérieure) avec la charge de travail **.NET MAUI**
- .NET 8 SDK
- Pour la ligne de commande : `dotnet workload install maui-android`

## Ouvrir dans Visual Studio

Ouvrir le fichier `AndroidApp.sln`, choisir la configuration **Debug|Any CPU** (ou Release),
sélectionner un émulateur Android (ou un appareil connecté) puis lancer avec F5.

## Compiler en ligne de commande

```bash
dotnet build AndroidApp/AndroidApp.csproj -f net8.0-android
```

## Contenu

- `MainPage` : un libellé, un bouton et un compteur de clics.
- Projet multiplateforme .NET MAUI ciblant uniquement Android (`net8.0-android`).
