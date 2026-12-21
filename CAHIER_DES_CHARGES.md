# Snowtopia Economy : cahier des charges (v1)

## 1. Objectif

Ajouter à Snowtopia une vraie gestion d'argent : tout ce qu'on construit, recherche ou fait tourner coûte de l'argent, et la station doit en gagner grâce à ses skieurs.

Principes :
- **Aucun fichier d'origine du jeu n'est modifié.** Le mod est un plugin BepInEx, retirable à tout moment.
- **Jamais bloqué.** Même à découvert, les skieurs continuent d'arriver et la banque prête de l'argent.
- **Lisible.** Le prix est visible avant de payer, et un bilan explique d'où vient l'argent.
- **Réglable.** Les grands équilibres sont dans un fichier de configuration.

## 2. Ce qui rapporte

| Source | Quand | Montant |
|---|---|---|
| Forfait de ski | à l'arrivée du skieur | prix fixé par le joueur × durée du séjour |
| Services (soupe, thé, massage...) | quand le skieur a été servi | 5 à 35 € selon le bâtiment |
| Bonus de satisfaction | au départ du skieur | 0 à 20 €, à partir de 30 % de satisfaction |

**Prix du forfait** (10 à 120 €) : le joueur le choisit. Chaque station a un *prix juste*, qui monte avec les pistes, les remontées, les services et la réputation. Au-dessus du prix juste, moins de skieurs viennent ; en dessous, un peu plus.

## 3. Ce qui coûte

| Dépense | Règle |
|---|---|
| Remontées | prix de base + prix au mètre, selon le modèle |
| Pistes | prix au mètre selon la largeur (6 / 9 / 13 €) × difficulté |
| Bâtiments | prix fixe |
| Décorations | 150 à 900 € selon leur attractivité |
| Recherches | 1 500 / 5 000 / 12 000 € selon le palier, payés au lancement |
| Modernisation d'une remontée | prix du nouveau modèle − 50 % de l'ancien |
| Salaires | 6 € par heure de jeu et par employé affecté |
| Énergie et entretien | par heure, pour chaque remontée et bâtiment ouvert, et au mètre de piste |

**Remboursements** : démolir rend 50 % du prix, ou 100 % si le chantier n'est pas fini. Annuler une recherche rembourse la part non réalisée.

**Banque** : emprunts de 10 000, 25 000 ou 50 000 €, à 10 % d'intérêt, remboursés sur 10 jours. Un seul emprunt à la fois.

**Découvert** : sous 0 €, on ne peut plus construire ni lancer de recherche, mais la station continue de fonctionner.

## 4. Départ

- Nouvelle partie : **25 000 €**, assez pour une loge de bâtisseur, une remontée, une piste, un service et l'entretien.
- Partie existante sans argent : 25 000 € + 25 000 € par niveau de réputation. Rien n'est facturé rétroactivement.

## 5. Interface

- Solde et résultat du jour en haut à gauche, à la place libre.
- Clic sur le solde (ou touche **F7**) : fenêtre Finances avec bilan du jour et de la veille, réglage du forfait, banque.
- Prix dans les infobulles de construction, et à côté du curseur pendant le placement (rouge si trop cher).
- Icônes générées avec Gemini.

## 6. Sauvegarde

L'argent est stocké à part, dans `AppData\LocalLow\Tea For Two\Snowtopia\SnowtopiaEconomy`, un petit fichier par sauvegarde. Les sauvegardes du jeu ne reçoivent aucune donnée du mod et restent lisibles sans lui.

## 7. Plan de réalisation

1. Analyse du code et export des valeurs réelles du jeu
2. Chargeur de mods BepInEx
3. Moteur : solde, prix, revenus, charges, emprunt, sauvegarde
4. Accroches dans le jeu : construction, démolition, recherche, visiteurs
5. Interface et images
6. Tests automatiques en jeu, puis équilibrage

## 8. Critères de réussite

- Chaque construction débite exactement le prix affiché, une seule fois.
- Une piste qui en croise une autre ne fait pas repayer l'ancienne.
- Sans argent, la construction est refusée avec un message.
- Charger une partie ne débite rien et restaure le bon solde.
- Une station de départ correcte est rentable, sans être riche tout de suite.

## 9. Équilibrage mesuré en jeu

| Station | Skieurs par jour | Bénéfice par jour |
|---|---|---|
| Base (2 téléskis, 2 pistes, 5 bâtiments, forfait 35 €) | environ 60 | environ 1 600 € |
| Grande (11 remontées, 23 pistes, 19 services, forfait 90 €) | environ 350 | environ 28 000 € |

Mesures faites en simulation accélérée. Le chiffre de la petite station est corrigé de la hausse d'entretien décidée ensuite (mesuré à 1 800 € avant). Celui de la grande vient de 3 heures de jeu extrapolées à la journée.
