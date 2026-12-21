# Snowtopia Economy

Un mod qui ajoute l'argent à **Snowtopia** : tout ce que tu construis se paie, et ta station gagne de l'argent grâce à ses skieurs.

![La fenêtre Finances du mod](apercu.jpg)

## Installer

Il faut Snowtopia sur Steam, sous Windows (testé avec la version 1.1.1 du jeu).

1. En haut de cette page, clique sur le bouton vert **Code**, puis sur **Download ZIP**.
2. Ferme le jeu et extrais tout ce que tu as téléchargé.
3. Double-clique sur `INSTALLER.bat`. Il trouve le jeu tout seul.
4. Lance Snowtopia depuis Steam : ton solde s'affiche en haut à gauche.

Windows peut afficher un avertissement, car le fichier vient d'Internet. Tu peux aussi installer à la main : copie le contenu du dossier `fichiers` à côté de `Snowtopia.exe`.

L'aide complète (installation à la main, sauvegardes, dépannage) est dans [README.txt](README.txt).

## Comment ça marche

| Ce qui rapporte | Ce qui coûte |
|---|---|
| Forfaits de ski, au prix que tu choisis | Remontées, pistes, bâtiments, décorations |
| Services : boissons, repas, massages... | Recherches et modernisations |
| Prime quand un skieur repart content | Salaires et entretien, à chaque heure |

- Tu démarres avec 25 000 €. Les anciennes parties reçoivent un budget selon leur réputation.
- Clique sur ton solde ou appuie sur **F7** pour ouvrir les Finances : bilan, forfait et prêts.
- Démolir rend 50 % du prix, ou 100 % si le chantier n'est pas fini.
- Un forfait trop cher fait venir moins de skieurs.

La difficulté se règle dans `BepInEx\config\snowtopia.economy.cfg`, créé au premier lancement.

## Désinstaller

Supprime `BepInEx\plugins\SnowtopiaEconomy` dans le dossier du jeu. Aucun fichier d'origine du jeu n'est modifié.

## Pour les développeurs

Le code est dans [`code_source`](code_source). Avec le SDK .NET, et le jeu équipé de BepInEx :

```
dotnet build code_source -c Release -p:GameDir="C:\chemin\vers\Snowtopia"
```

Les règles et l'équilibrage sont décrits dans le [cahier des charges](CAHIER_DES_CHARGES.md).

## Crédits

Mod non officiel, sans lien avec Tea For Two, le studio de Snowtopia. Images créées avec Gemini, code écrit avec Claude.
Le dossier `fichiers` contient [BepInEx](https://github.com/BepInEx/BepInEx) 5.4.23.6, non modifié, sous licence LGPL 2.1.
