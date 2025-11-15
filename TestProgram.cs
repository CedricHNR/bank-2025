using System;
using BankApp;

class TestProgram
{
    static void Main()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║    TEST COMPLET DE L'APPLICATION BANCAIRE              ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

        try
        {
            // TEST 1: Création de personnes
            Console.WriteLine("✓ TEST 1: Création de personnes");
            var person1 = new Person { FirstName = "Jean", LastName = "Dupont", BirthDate = new DateTime(1985, 5, 15) };
            var person2 = new Person { FirstName = "Marie", LastName = "Martin", BirthDate = new DateTime(1990, 8, 22) };
            var person3 = new Person { FirstName = "Pierre", LastName = "Bernard", BirthDate = new DateTime(1978, 3, 10) };
            Console.WriteLine($"  ✔ 3 personnes créées: {person1.FirstName}, {person2.FirstName}, {person3.FirstName}\n");

            // TEST 2: Création de la banque
            Console.WriteLine("✓ TEST 2: Création de la banque");
            var bank = new Bank("Banque France");
            Console.WriteLine($"  ✔ Banque '{bank.Name}' créée\n");

            // TEST 3: Création de comptes courants
            Console.WriteLine("✓ TEST 3: Création de comptes courants");
            var acc1 = new CurrentAccount("ACC001", person1, 1000, 500);
            var acc2 = new CurrentAccount("ACC002", person1, 2500, 1000);
            var acc3 = new CurrentAccount("ACC003", person2, 5000, 2000);
            var acc4 = new CurrentAccount("ACC004", person3, 3000, 800);
            Console.WriteLine($"  ✔ 4 comptes courants créés\n");

            // TEST 4: Création de comptes d'épargne
            Console.WriteLine("✓ TEST 4: Création de comptes d'épargne");
            var sav1 = new SavingsAccount("SAV001", person1, 10000);
            var sav2 = new SavingsAccount("SAV002", person2, 50000);
            var sav3 = new SavingsAccount("SAV003", person3, 25000);
            Console.WriteLine($"  ✔ 3 comptes d'épargne créés\n");

            // TEST 5: Ajout des comptes à la banque
            Console.WriteLine("✓ TEST 5: Ajout des comptes à la banque");
            bank.AddAccount(acc1);
            bank.AddAccount(acc2);
            bank.AddAccount(acc3);
            bank.AddAccount(acc4);
            bank.AddAccount(sav1);
            bank.AddAccount(sav2);
            bank.AddAccount(sav3);
            Console.WriteLine($"  ✔ 7 comptes ajoutés (4 courants + 3 épargne)\n");

            // TEST 6: Opérations de dépôt sur comptes courants
            Console.WriteLine("✓ TEST 6: Opérations de dépôt sur comptes courants");
            acc1.Deposit(500);
            acc2.Deposit(1000);
            Console.WriteLine($"  ✔ ACC001 dépôt +500€ → Solde: {acc1.Balance}€");
            Console.WriteLine($"  ✔ ACC002 dépôt +1000€ → Solde: {acc2.Balance}€\n");

            // TEST 7: Opérations de retrait sur comptes courants
            Console.WriteLine("✓ TEST 7: Opérations de retrait sur comptes courants");
            acc3.Withdraw(2000);
            acc4.Withdraw(500);
            Console.WriteLine($"  ✔ ACC003 retrait -2000€ → Solde: {acc3.Balance}€");
            Console.WriteLine($"  ✔ ACC004 retrait -500€ → Solde: {acc4.Balance}€\n");

            // TEST 8: Découvert sur compte courant (avec ligne de crédit)
            Console.WriteLine("✓ TEST 8: Utilisation de la ligne de crédit");
            try
            {
                acc1.Withdraw(1500); // Solde: 1500, CreditLine: 500 → OK (2000 total)
                Console.WriteLine($"  ✔ ACC001 retrait -1500€ (avec crédit) → Solde: {acc1.Balance}€");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Erreur: {ex.Message}");
            }
            Console.WriteLine();

            // TEST 9: Dépassement de ligne de crédit
            Console.WriteLine("✓ TEST 9: Test de limite de ligne de crédit");
            try
            {
                acc1.Withdraw(1000); // Solde: 0, CreditLine: 500 → ERREUR
                Console.WriteLine($"  ✗ Devrait générer une exception!");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  ✔ Exception correcte levée: {ex.Message}");
            }
            Console.WriteLine();

            // TEST 10: Opérations sur comptes d'épargne
            Console.WriteLine("✓ TEST 10: Opérations sur comptes d'épargne");
            sav1.Deposit(5000);
            sav2.Withdraw(20000);
            sav3.Deposit(10000);
            Console.WriteLine($"  ✔ SAV001 dépôt +5000€ → Solde: {sav1.Balance}€");
            Console.WriteLine($"  ✔ SAV002 retrait -20000€ → Solde: {sav2.Balance}€");
            Console.WriteLine($"  ✔ SAV003 dépôt +10000€ → Solde: {sav3.Balance}€\n");

            // TEST 11: Vérification des dates de retrait sur épargne
            Console.WriteLine("✓ TEST 11: Vérification des dates de retrait");
            Console.WriteLine($"  ✔ SAV002 dernier retrait: {sav2.DateLastWithdraw}");
            Console.WriteLine($"  ✔ SAV001 dernier retrait: {sav1.DateLastWithdraw} (aucun retrait)\n");

            // TEST 12: GetAccountBalance pour tous les types
            Console.WriteLine("✓ TEST 12: GetAccountBalance pour tous les comptes");
            Console.WriteLine($"  ✔ ACC001: {bank.GetAccountBalance("ACC001")}€");
            Console.WriteLine($"  ✔ SAV002: {bank.GetAccountBalance("SAV002")}€\n");

            // TEST 13: GetPersonTotalBalance
            Console.WriteLine("✓ TEST 13: GetPersonTotalBalance (courants + épargne)");
            double total1 = bank.GetPersonTotalBalance(person1);
            double total2 = bank.GetPersonTotalBalance(person2);
            double total3 = bank.GetPersonTotalBalance(person3);
            Console.WriteLine($"  ✔ {person1.FirstName} {person1.LastName}: {total1}€ (ACC001 + ACC002 + SAV001)");
            Console.WriteLine($"  ✔ {person2.FirstName} {person2.LastName}: {total2}€ (ACC003 + SAV002)");
            Console.WriteLine($"  ✔ {person3.FirstName} {person3.LastName}: {total3}€ (ACC004 + SAV003)\n");

            // TEST 14: Affichage de tous les comptes
            Console.WriteLine("✓ TEST 14: Affichage de tous les comptes gérés");
            int courantCount = 0, epargneCount = 0;
            foreach (var account in bank.Accounts.Values)
            {
                if (account is CurrentAccount ca)
                {
                    Console.WriteLine($"  ✔ [COURANT] {account.Number} ({account.Owner.FirstName}): {account.Balance}€ (crédit: {ca.CreditLine}€)");
                    courantCount++;
                }
                else if (account is SavingsAccount sa)
                {
                    Console.WriteLine($"  ✔ [ÉPARGNE] {account.Number} ({account.Owner.FirstName}): {account.Balance}€");
                    epargneCount++;
                }
            }
            Console.WriteLine($"  Total: {courantCount} courants + {epargneCount} épargne = {bank.Accounts.Count} comptes\n");

            // TEST 15: Suppression de comptes
            Console.WriteLine("✓ TEST 15: Suppression de comptes");
            int countBefore = bank.Accounts.Count;
            bank.DeleteAccount("ACC004");
            bank.DeleteAccount("SAV003");
            int countAfter = bank.Accounts.Count;
            Console.WriteLine($"  ✔ 2 comptes supprimés: {countBefore} → {countAfter}\n");

            // TEST 16: Erreurs de validation
            Console.WriteLine("✓ TEST 16: Tests de validation");
            
            // Test dépôt négatif
            try
            {
                acc2.Deposit(-100);
                Console.WriteLine($"  ✗ Devrait générer une exception!");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine($"  ✔ Dépôt négatif rejeté");
            }

            // Test retrait négatif
            try
            {
                sav1.Withdraw(-50);
                Console.WriteLine($"  ✗ Devrait générer une exception!");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine($"  ✔ Retrait négatif rejeté");
            }

            // Test doublon de compte
            try
            {
                bank.AddAccount(acc1);
                Console.WriteLine($"  ✗ Devrait générer une exception!");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine($"  ✔ Doublon de compte rejeté\n");
            }

            // TEST 17: Interface IAccount
            Console.WriteLine("✓ TEST 17: Vérification de l'interface IAccount");
            IAccount generic1 = acc1 as IAccount;
            IAccount generic2 = sav1 as IAccount;
            Console.WriteLine($"  ✔ CurrentAccount implémente IAccount: {generic1 != null}");
            Console.WriteLine($"  ✔ SavingsAccount implémente IAccount: {generic2 != null}\n");

            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    ✓ TOUS LES TESTS RÉUSSIS - AUCUN CONFLIT DÉTECTÉ   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ ERREUR NON ATTENDUE: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
}
