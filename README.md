# RGZ_MVVM — Dictionnaire de termes (Hash Table + MVVM)

Application WPF moderne pour la gestion de dictionnaires de termes, developpee avec une table de hachage et l'architecture MVVM.

## Fonctionnalites

- Table de hachage performante avec resolution des collisions par chainage
- Redimensionnement automatique de la table lorsque le facteur de charge est depasse
- Sauvegarde et chargement des dictionnaires au format JSON
- Fonction Annuler la derniere operation (Undo)
- Ajout, suppression, renommage de termes et modification des definitions
- Gestion et selection de plusieurs dictionnaires
- Architecture propre MVVM avec CommunityToolkit.Mvvm
- Respect complet des principes SOLID

## Structure du projet

```
RGZ_MVVM_Refactored/
├── HashTableDictionary/          # Bibliotheque (Model)
│   ├── HashTableDictionaryService.cs
│   ├── DictionaryEntry.cs
│   ├── JsonStorageService.cs
│   ├── UndoService.cs
│   ├── IDictionaryService.cs
│   ├── IStorageService.cs
│   └── IUndoService.cs
│
└── WPF/                          # Application (View + ViewModel)
    ├── ViewModels/
    │   ├── MainViewModel.cs
    │   └── DictionarySelectionViewModel.cs
    ├── Views/
    │   ├── MainWindow.xaml
    │   └── DictionarySelectionWindow.xaml
    ├── Models/
    │   └── TermItem.cs
    └── App.xaml.cs
```

## Comment executer le projet

1. Ouvrez la solution `RGZ_MVVM_Refactored/RGZ.sln`
2. Assurez-vous d'avoir .NET 9.0 (ou superieur) installe
3. Lancez le projet WPF
4. Choisissez ou creez un dictionnaire → commencez a travailler

## Fonctionnalites principales

### Fenetre de selection des dictionnaires
- Creation de nouveaux dictionnaires
- Suppression de dictionnaires
- Dictionnaires predefinis au premier lancement
- Sauvegarde de la liste dans `dictionaries.cfg`

### Fenetre principale
- Ajout d'un terme
- Modification de la definition
- Renommage d'un terme
- Suppression d'un terme
- Annulation de la derniere operation (Undo)
- Sauvegarde au format JSON
- Chargement depuis un fichier JSON
- Statistiques de la table de hachage

## Particularites techniques

### Table de hachage
- Algorithme de hachage : djb2
- Resolution des collisions : chainage (chaining)
- Redimensionnement dynamique vers le prochain nombre premier
- Recherche insensible a la casse

### Architecture
- Injection de dependances
- Principe d'inversion des dependances (DIP)
- Principe ouvert/ferme (OCP) — possibilite d'ajouter d'autres formats de sauvegarde
- Utilisation de `ObservableCollection` + CommunityToolkit.Mvvm
- Separation claire des modeles : domaine (`DictionaryEntry`) et presentation (`TermItem`)

## Format de sauvegarde

Les fichiers sont sauvegardes au format JSON
