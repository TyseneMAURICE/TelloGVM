# Projet application pour le drone Tello

## Ce projet à pour but de pouvoir:
-  Contrôler le Tello (en console et avec une interface graphique)
-  Pouvoir enregistrer des vidéos
-  Crée un plan de vol définis (en console et avec une interface graphique)

## Contrôle du Tello

Les contrôles du Tello pour la partie console.

```
     TOUCHE     |   COMMANDES
         0      |    Arrête le drone et quitte le vol manuel
         ²      |    Démarre le drone ");
         &      |    Augmente la distance à parcourir de 10
         é      |    Diminue la distance à parcourir de 10

         Z      |    Avancer
         S      |    Reculer
         Q      |    Gauche
         D      |    Droite
         A      |    Monter
         E      |    Descendre
         R      |    Tourner à gauche
         T      |    Tourner à droite

         1      |    Donne le temps de vol du Tello
         2      |    Donne la batterie du Tello
         3      |    Donne la hauteur en Cm

         I      |    Enregistrement lancé
         P      |    Enregistrement arrêté
```

Pour la partie graphique il suffit d'appuyer sur des boutons.

## Plan de vol

Le plan de vol vous permet de faire voyager le drone d'un point A à un point B.

### Condition:
- Il faut un .txt
- Il faut avoir un plan de vol concret, vous ne pouvez pas arrêtez le drone pendant le voyage
- Il faut un chemin d'accès complet (du C:\ au .txt) voir -> [Tuto pour copier le chemin complet](https://www.win10.fr/copier-chemin-acces-complet-fichier-windows10)

     ### Syntaxe
```
`#ffffff`ATTENTION -> Ne pas mettre l'unité, automatiquement en Cm
ATTENTION -> Majuscule et minuscule ne dérange pas
ATTENTION -> La distance doit être un chiffre entre 20 et 500
```

```
     Avancer (distance)
     Reculer (distance)
     Gauche  (distance) -> Vas à gauche
     Droite  (distance) -> Vas à droite
     Monter  (distance)
    Descendre (distance)
    Tourner (degrès positif) -> Tourne à droite
     Tourner (degrès négatif) -> Tourne à gauche
   Repeter (nombre de fois) (mouvement) -> Répétition un certain nombre de fois tout les mouvement noté après
   Repeter (mouvement) si (condition) (signe) (limite) -> Répétition avec une condition(batterie,hauteur,temp de vol, distance parcouru) un signe (>,=,<), et une limite par exemple batterie > 50
   Condition -> batterie,hauteur,temp de vol, distance parcouru
   Signe -> >,=,<
   Limite -> Chiffre de 0 à 100
```
