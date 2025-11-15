using System;
using BankApp;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Application Banque ===\n");

        // Créer des personnes
        var person1 = new Person { FirstName = "Jean", LastName = "Dupont", BirthDate = new DateTime(1985, 5, 15) };
        var person2 = new Person { FirstName = "Marie", LastName = "Martin", BirthDate = new DateTime(1990, 8, 22) };

        // Créer une banque
        var bank = new Bank("Banque France");
        Console.WriteLine($"Banque créée : {bank.Name}\n");

        // Créer des comptes courants
        var account1 = new CurrentAccount("ACC001", person1, 1000, 500);
        var account2 = new CurrentAccount("ACC002", person1, 2500, 1000);
        var account3 = new CurrentAccount("ACC003", person2, 5000, 2000);

        // Ajouter les comptes courants à la banque
        bank.AddAccount(account1);
        bank.AddAccount(account2);
        bank.AddAccount(account3);
        Console.WriteLine("3 comptes courants ajoutés à la banque.\n");

        // Créer des comptes d'épargne
        var savingsAccount1 = new SavingsAccount("SAV001", person1, 10000);
        var savingsAccount2 = new SavingsAccount("SAV002", person2, 50000);
        Console.WriteLine("2 comptes d'épargne créés.\n");

        // Ajouter les comptes d'épargne à la banque
        bank.AddAccount(savingsAccount1);
        bank.AddAccount(savingsAccount2);
        Console.WriteLine("2 comptes d'épargne ajoutés à la banque.\n");

        // Afficher les comptes
        Console.WriteLine("=== État de tous les comptes (courants et épargne) ===");
        foreach (var account in bank.Accounts.Values)
        {
            string accountType = account is CurrentAccount ? "Courant" : "Épargne";
            Console.WriteLine($"[{accountType}] Compte {account.Number} - Propriétaire: {account.Owner.FirstName} {account.Owner.LastName}");
            Console.WriteLine($"  Solde: {account.Balance}€\n");
        }

        // Effectuer des opérations sur comptes courants
        Console.WriteLine("=== Opérations sur comptes courants ===");
        account1.Deposit(500);
        Console.WriteLine($"Dépôt de 500€ sur ACC001. Nouveau solde: {account1.Balance}€\n");

        account2.Withdraw(300);
        Console.WriteLine($"Retrait de 300€ sur ACC002. Nouveau solde: {account2.Balance}€\n");

        // Effectuer des opérations sur comptes d'épargne
        Console.WriteLine("=== Opérations sur comptes d'épargne ===");
        savingsAccount1.Deposit(5000);
        Console.WriteLine($"Dépôt de 5000€ sur SAV001. Nouveau solde: {savingsAccount1.Balance}€\n");

        savingsAccount2.Withdraw(10000);
        Console.WriteLine($"Retrait de 10000€ sur SAV002. Nouveau solde: {savingsAccount2.Balance}€");
        Console.WriteLine($"Dernier retrait: {savingsAccount2.DateLastWithdraw}\n");

        // Afficher les soldes
        Console.WriteLine("=== Soldes des comptes courants ===");
        Console.WriteLine($"Solde ACC001: {bank.GetAccountBalance("ACC001")}€");
        Console.WriteLine($"Solde ACC002: {bank.GetAccountBalance("ACC002")}€");
        Console.WriteLine($"Solde ACC003: {bank.GetAccountBalance("ACC003")}€\n");

        // Afficher la somme des comptes courants par personne
        Console.WriteLine("=== Somme totale des comptes courants par personne ===");
        Console.WriteLine($"Total {person1.FirstName} {person1.LastName}: {bank.GetPersonTotalBalance(person1)}€");
        Console.WriteLine($"Total {person2.FirstName} {person2.LastName}: {bank.GetPersonTotalBalance(person2)}€\n");

        // Afficher le total des comptes d'épargne par personne
        Console.WriteLine("=== Soldes des comptes d'épargne ===");
        Console.WriteLine($"SAV001 ({person1.FirstName}): {savingsAccount1.Balance}€");
        Console.WriteLine($"SAV002 ({person2.FirstName}): {savingsAccount2.Balance}€\n");

        // Supprimer un compte courant
        bank.DeleteAccount("ACC001");
        Console.WriteLine("Compte courant ACC001 supprimé.\n");

        Console.WriteLine($"Nombre de comptes courants restants: {bank.Accounts.Count}");
    }
}
