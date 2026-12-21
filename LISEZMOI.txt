SNOWTOPIA ECONOMY  (version 1.0)
================================

Ce mod ajoute l'argent à Snowtopia : tout ce que tu construis se paie,
et ta station gagne de l'argent grâce à ses skieurs.

Il faut : Snowtopia sur Steam, sous Windows (testé avec la version 1.1.1).


INSTALLER
---------
1. Ferme Snowtopia.
2. Extrais tout le .zip (clic droit > Extraire tout).
3. Double-clique sur INSTALLER.bat. Il trouve le jeu tout seul.
4. Lance le jeu depuis Steam. Ton solde s'affiche en haut à gauche.

Windows peut afficher un avertissement, car le fichier vient d'Internet.
Si tu fais confiance à la personne qui te l'a donné : "Informations
complémentaires", puis "Exécuter quand même". Sinon, installe à la main.


INSTALLER À LA MAIN
-------------------
1. Dans Steam : clic droit sur Snowtopia > Gérer > Parcourir les fichiers locaux.
2. Copie tout le contenu du dossier "fichiers" dans ce dossier,
   à côté de Snowtopia.exe.
   Si tu as déjà BepInEx, copie seulement
   fichiers\BepInEx\plugins\SnowtopiaEconomy dans BepInEx\plugins.


COMMENT JOUER
-------------
- Nouvelle partie : 25 000 €. Une ancienne partie reçoit 25 000 €,
  plus 25 000 € par niveau de réputation.
- Clique sur ton solde, ou appuie sur F7, pour ouvrir les Finances :
  bilan, prix du forfait et prêts.
- Les prix s'affichent dans les infobulles et près du curseur
  (en rouge si c'est trop cher).

Ce qui rapporte : les forfaits de ski, les services (boissons, repas,
massages...) et une prime quand un skieur repart content.
Ce qui coûte : constructions, décorations, recherches, modernisations,
salaires et entretien.
Démolir rend 50 % du prix, ou 100 % si le chantier n'est pas fini.

Forfait trop cher = moins de skieurs. Le bouton "Prix juste" le règle
selon la taille de ta station.
Sous 0 €, plus de construction possible, mais la station continue de tourner.


CHANGER LA DIFFICULTÉ
---------------------
Lance le jeu une fois, ferme-le, puis ouvre avec le Bloc-notes :
BepInEx\config\snowtopia.economy.cfg
Tu peux y changer l'argent de départ, les coûts, les revenus, les salaires
et la touche des Finances.


SAUVEGARDES
-----------
L'argent est gardé dans des fichiers à part. Par prudence, fais quand même
une copie de tes sauvegardes avant d'essayer. Elles sont ici :
%USERPROFILE%\AppData\LocalLow\Tea For Two\Snowtopia\Saved


DÉSINSTALLER
------------
Dans le dossier du jeu, supprime BepInEx\plugins\SnowtopiaEconomy.
Si tu n'as pas d'autre mod, supprime aussi le dossier BepInEx et les fichiers
winhttp.dll, doorstop_config.ini, .doorstop_version et changelog.txt.


ÇA NE MARCHE PAS ?
------------------
- Pas de solde affiché : vérifie que winhttp.dll est bien à côté de
  Snowtopia.exe et que BepInEx\plugins\SnowtopiaEconomy existe.
- "Windows refuse l'écriture" : clic droit sur INSTALLER.bat >
  Exécuter en tant qu'administrateur.
- Le jeu a eu une mise à jour : le mod peut demander une nouvelle version.
- Pour demander de l'aide, envoie le fichier BepInEx\LogOutput.log.


CONTENU DU DOSSIER
------------------
INSTALLER.bat            à double-cliquer
fichiers                 le mod et le chargeur BepInEx, copiés dans le jeu
fichiers_installateur    le script utilisé par INSTALLER.bat
code_source              le code du mod, pour les curieux
apercu.jpg               la fenêtre Finances


CRÉDITS
-------
Mod non officiel, sans lien avec Tea For Two, le studio de Snowtopia.
Images créées avec Gemini, code écrit avec Claude.
Chargeur de mods : BepInEx 5.4.23.6, logiciel libre (LGPL 2.1), non modifié :
https://github.com/BepInEx/BepInEx
