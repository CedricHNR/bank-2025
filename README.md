# BankApp - Gestion Bancaire en C#

Application de gestion bancaire complète développée en C# avec .NET 10.0.

## 📋 Description

BankApp est une application console qui simule un système bancaire avec support pour :
- **Comptes courants** avec ligne de crédit (découvert autorisé)
- **Comptes d'épargne** avec suivi des retraits
- **Gestion centralisée** des comptes par une banque
- **Opérations bancaires** : dépôts, retraits, calculs de soldes

## 🏗️ Structure du Projet

```
BankAppProject/
├── Person.cs              # Classe représentant une personne
├── CurrentAccount.cs      # Compte courant avec ligne de crédit
├── SavingsAccount.cs      # Compte d'épargne
├── Bank.cs                # Gestion centralisée des comptes
├── Program.cs             # Application de démonstration
├── TestProgram.cs         # Suite de tests complète (17 tests)
├── BankAppProject.csproj  # Fichier projet .NET
└── .gitignore             # Fichiers ignorés par Git
```

## 🎯 Fonctionnalités Principales

### Classe `Person`
- `FirstName` : Prénom
- `LastName` : Nom
- `BirthDate` : Date de naissance

### Classe `CurrentAccount` (Compte Courant)
- `Number` : Numéro du compte
- `Balance` : Solde (lecture seule)
- `CreditLine` : Ligne de crédit autorisée
- `Owner` : Propriétaire du compte
- Méthodes : `Deposit()`, `Withdraw()`

### Classe `SavingsAccount` (Compte d'Épargne)
- `Number` : Numéro du compte
- `Balance` : Solde (lecture seule)
- `DateLastWithdraw` : Date du dernier retrait
- `Owner` : Propriétaire du compte
- Méthodes : `Deposit()`, `Withdraw()`

### Classe `Bank`
- Gère tous les types de comptes via l'interface `IAccount`
- Méthodes principales :
  - `AddAccount()` : Ajouter un compte
  - `DeleteAccount()` : Supprimer un compte
  - `GetAccountBalance()` : Obtenir le solde d'un compte
  - `GetPersonTotalBalance()` : Calculer le total pour une personne

## 🚀 Installation et Utilisation

### Prérequis
- .NET 10.0 SDK ou compatible
- Git

### Cloner le dépôt
```bash
git clone https://github.com/CedricHNR/BankApp.git
cd BankApp
```

### Compiler et exécuter
```bash
dotnet build
dotnet run
```

### Exécuter les tests
```bash
dotnet run --project .\BankAppProject.csproj
```

## ✅ Tests

Le projet inclut une suite complète de 17 tests dans `TestProgram.cs` qui couvre :

1. ✓ Création de personnes
2. ✓ Création de la banque
3. ✓ Création de comptes courants et d'épargne
4. ✓ Ajout de comptes à la banque
5. ✓ Dépôts sur comptes courants
6. ✓ Retraits sur comptes courants
7. ✓ Utilisation de la ligne de crédit
8. ✓ Limites de ligne de crédit
9. ✓ Opérations sur comptes d'épargne
10. ✓ Suivi des dates de retrait
11. ✓ GetAccountBalance pour tous les types
12. ✓ GetPersonTotalBalance (courants + épargne)
13. ✓ Affichage de tous les comptes mélangés
14. ✓ Suppression de comptes
15. ✓ Validations (montants négatifs, doublons)
16. ✓ Implémentation d'interface IAccount
17. ✓ Aucun conflit détecté

**Résultat : TOUS LES TESTS RÉUSSIS ✓**

## 🔒 Sécurité

- Synchronisation thread-safe avec `lock` sur les soldes
- Validations strictes des entrées
- Gestion d'exceptions appropriée

## 📝 Exemple d'Utilisation

```csharp
// Créer une personne
var person = new Person 
{ 
    FirstName = "Jean", 
    LastName = "Dupont", 
    BirthDate = new DateTime(1985, 5, 15) 
};

// Créer une banque
var bank = new Bank("Banque France");

// Créer un compte courant
var account = new CurrentAccount("ACC001", person, 1000, 500);

// Ajouter à la banque
bank.AddAccount(account);

// Effectuer des opérations
account.Deposit(500);      // Dépôt de 500€
account.Withdraw(200);     // Retrait de 200€

// Consulter le solde
double balance = bank.GetAccountBalance("ACC001");
```

## 📊 Architecture

L'application utilise une architecture orientée objet avec :
- **Interface `IAccount`** : Abstraction générique pour tous les types de comptes
- **Héritage** : CurrentAccount et SavingsAccount héritent de comportements communs
- **Polymorphisme** : La Banque traite tous les comptes de manière uniforme
- **Encapsulation** : Propriétés privées avec accès contrôlé

## 👨‍💻 Développeur

**Cédric Heinrich**  
Email : cedric.heinrich@gmail.com  
GitHub : [@CedricHNR](https://github.com/CedricHNR)

## 📄 Licence

Ce projet est fourni à titre d'exemple éducatif.

---

**Dernière mise à jour** : 15 novembre 2025
