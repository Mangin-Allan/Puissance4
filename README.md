# Puissance 4 - Jeu de Stratégie

Une implémentation complète et modulaire du jeu de Puissance 4, développée avec une architecture logicielle permettant la logique métier, la persistance des données et l'interface utilisateur.

## 🚀 Fonctionnalités

- **Modes de jeu variés** : 
    - Joueur contre Joueur (Humain vs Humain).
    - Joueur contre Intelligence Artificielle (IA).
- **Niveaux d'IA** : Plusieurs niveaux de difficulté (Facile, Moyen, Difficile) utilisant différents algorithmes de décision.
- **Persistance des données** : Système de sauvegarde et de chargement permettant de reprendre une partie en cours.
- **Multi-plateforme** : 
    - Application graphique via **.NET MAUI**.
    - Version console pour une exécution rapide en ligne de commande.
- **Tests Unitaires** : Couverture des règles métier et des comportements des joueurs.

## 🛠 Technologies utilisées

- **Langage** : C#
- **Frameworks** : .NET, .NET MAUI
- **Tests** : Xunit

## 🏗 Architecture du projet

Le projet est structuré de manière modulaire pour faciliter la maintenance et l'évolutivité :

- **`ModelPuissance4`** : Le cœur du jeu. Contient les règles métier, la gestion du plateau, les différents types de joueurs (Humain, IA) et les algorithmes de décision.
- **`Persistance`** : Gère la lecture et l'écriture des données pour sauvegarder l'état du jeu.
- **`Puissance4App`** : L'interface utilisateur graphique développée avec .NET MAUI.
- **`ConsolePuissance4`** : Une implémentation alternative en ligne de commande.
- **`TestModel`** : Suite de tests unitaires pour valider la logique du modèle.

## ⚙️ Installation et Lancement

1. **Prérequis** : Assurez-vous d'avoir le SDK .NET installé sur votre machine.
2. **Clonage du dépôt** :
   ```bash
   git clone https://github.com/votre-utilisateur/Puissance4.git
   ```
3. **Ouverture du projet** : Ouvrez le fichier `puissance4.sln` avec Visual Studio ou VS Code.
4. **Compilation et Exécution** :
   - Pour l'application MAUI : Lancez le projet `Puissance4App`.
   - Pour la version console : Lancez le projet `ConsolePuissance4`.

## 👥 Auteurs

- **Leloup Malo**
- **Ballerat Damien**
- **Mangin Allan**

