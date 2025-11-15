using System;

namespace BankApp
{
    /// <summary>
    /// Représente un compte d'épargne avec numéro, propriétaire, solde et date du dernier retrait.
    /// </summary>
    public class SavingsAccount : IAccount
    {
        private readonly object _sync = new object();
        private double _balance;

        /// <summary>
        /// Numéro du compte d'épargne.
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Solde du compte d'épargne (lecture seule).
        /// </summary>
        public double Balance
        {
            get
            {
                lock (_sync) { return _balance; }
            }
        }

        /// <summary>
        /// Date du dernier retrait effectué sur ce compte.
        /// </summary>
        public DateTime DateLastWithdraw { get; set; }

        /// <summary>
        /// Propriétaire du compte d'épargne.
        /// </summary>
        public Person Owner { get; set; }

        /// <summary>
        /// Crée une nouvelle instance de <see cref="SavingsAccount"/>.
        /// </summary>
        /// <param name="number">Numéro du compte d'épargne.</param>
        /// <param name="owner">Propriétaire du compte.</param>
        /// <param name="initialBalance">Solde initial (par défaut 0).</param>
        public SavingsAccount(string number, Person owner, double initialBalance = 0)
        {
            if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Le numéro de compte est requis.", nameof(number));
            Owner = owner ?? throw new ArgumentNullException(nameof(owner));
            if (initialBalance < 0) throw new ArgumentOutOfRangeException(nameof(initialBalance), "Le solde initial ne peut pas être négatif.");

            Number = number;
            _balance = initialBalance;
            DateLastWithdraw = DateTime.MinValue;
        }

        /// <summary>
        /// Dépose une somme sur le compte d'épargne.
        /// </summary>
        /// <param name="amount">Montant à déposer (doit être &gt; 0).</param>
        public void Deposit(double amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Le montant du dépôt doit être strictement positif.");
            lock (_sync)
            {
                _balance += amount;
            }
        }

        /// <summary>
        /// Retire une somme du compte d'épargne.
        /// </summary>
        /// <param name="amount">Montant à retirer (doit être &gt; 0).</param>
        /// <exception cref="ArgumentOutOfRangeException">Si le montant est invalide.</exception>
        /// <exception cref="InvalidOperationException">Si les fonds ne couvrent pas le retrait.</exception>
        public void Withdraw(double amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Le montant du retrait doit être strictement positif.");
            lock (_sync)
            {
                if (amount > _balance) throw new InvalidOperationException("Fonds insuffisants pour effectuer ce retrait.");
                _balance -= amount;
                DateLastWithdraw = DateTime.Now;
            }
        }
    }
}
