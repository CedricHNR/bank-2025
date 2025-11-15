using System;
using System.Collections.Generic;

namespace BankApp
{
    /// <summary>
    /// Interface générique pour un compte bancaire.
    /// </summary>
    public interface IAccount
    {
        /// <summary>
        /// Numéro du compte.
        /// </summary>
        string Number { get; }

        /// <summary>
        /// Solde du compte.
        /// </summary>
        double Balance { get; }

        /// <summary>
        /// Propriétaire du compte.
        /// </summary>
        Person Owner { get; }
    }

    /// <summary>
    /// Représente une banque qui gère un ensemble de comptes bancaires (courants ou d'épargne).
    /// </summary>
    public class Bank
    {
        private readonly Dictionary<string, IAccount> _accounts = new Dictionary<string, IAccount>();

        /// <summary>
        /// Dictionnaire des comptes gérés par la banque (lecture seule).
        /// La clé est le numéro du compte.
        /// </summary>
        public IReadOnlyDictionary<string, IAccount> Accounts => _accounts.AsReadOnly();

        /// <summary>
        /// Nom de la banque.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Crée une nouvelle instance de <see cref="Bank"/>.
        /// </summary>
        /// <param name="name">Nom de la banque.</param>
        public Bank(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Le nom de la banque est requis.", nameof(name));
            Name = name;
        }

        /// <summary>
        /// Ajoute un compte à la banque.
        /// </summary>
        /// <param name="account">Le compte à ajouter (CurrentAccount ou SavingsAccount).</param>
        /// <exception cref="ArgumentNullException">Si le compte est null.</exception>
        /// <exception cref="InvalidOperationException">Si un compte avec le même numéro existe déjà.</exception>
        public void AddAccount(IAccount account)
        {
            if (account == null) throw new ArgumentNullException(nameof(account));
            if (_accounts.ContainsKey(account.Number))
                throw new InvalidOperationException($"Un compte avec le numéro '{account.Number}' existe déjà.");
            _accounts[account.Number] = account;
        }

        /// <summary>
        /// Supprime un compte de la banque.
        /// </summary>
        /// <param name="number">Numéro du compte à supprimer.</param>
        /// <exception cref="KeyNotFoundException">Si aucun compte avec ce numéro n'existe.</exception>
        public void DeleteAccount(string number)
        {
            if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Le numéro de compte est requis.", nameof(number));
            if (!_accounts.Remove(number))
                throw new KeyNotFoundException($"Aucun compte trouvé avec le numéro '{number}'.");
        }

        /// <summary>
        /// Retourne le solde d'un compte.
        /// </summary>
        /// <param name="number">Numéro du compte.</param>
        /// <returns>Le solde du compte.</returns>
        /// <exception cref="KeyNotFoundException">Si aucun compte avec ce numéro n'existe.</exception>
        public double GetAccountBalance(string number)
        {
            if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Le numéro de compte est requis.", nameof(number));
            if (!_accounts.TryGetValue(number, out var account))
                throw new KeyNotFoundException($"Aucun compte trouvé avec le numéro '{number}'.");
            return account.Balance;
        }

        /// <summary>
        /// Retourne la somme de tous les soldes des comptes d'une personne.
        /// </summary>
        /// <param name="person">La personne dont on veut calculer la somme totale des comptes.</param>
        /// <returns>La somme totale des soldes de tous les comptes de cette personne.</returns>
        /// <exception cref="ArgumentNullException">Si la personne est null.</exception>
        public double GetPersonTotalBalance(Person person)
        {
            if (person == null) throw new ArgumentNullException(nameof(person));
            double total = 0;
            foreach (var account in _accounts.Values)
            {
                if (account.Owner == person)
                {
                    total += account.Balance;
                }
            }
            return total;
        }
    }
}
