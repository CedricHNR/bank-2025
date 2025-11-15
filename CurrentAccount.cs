using System;

namespace BankApp
{
    /// <summary>
    /// Représente un compte courant simple avec numéro, propriétaire, solde et ligne de crédit.
    /// </summary>
    public class CurrentAccount : IAccount
    {
        private readonly object _sync = new object();
        private double _balance;

        /// <summary>
        /// Numéro du compte.
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Solde du compte (lecture seule).
        /// </summary>
        public double Balance
        {
            get
            {
                lock (_sync) { return _balance; }
            }
        }

        /// <summary>
        /// Ligne de crédit autorisée (overdraft).
        /// </summary>
        public double CreditLine { get; set; }

        /// <summary>
        /// Propriétaire du compte.
        /// </summary>
        public Person Owner { get; set; }

        /// <summary>
        /// Crée une nouvelle instance de <see cref="CurrentAccount"/>.
        /// </summary>
        /// <param name="number">Numéro du compte.</param>
        /// <param name="owner">Propriétaire du compte.</param>
        /// <param name="initialBalance">Solde initial (par défaut 0).</param>
        /// <param name="creditLine">Ligne de crédit autorisée (par défaut 0).</param>
        public CurrentAccount(string number, Person owner, double initialBalance = 0, double creditLine = 0)
        {
            if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Le numéro de compte est requis.", nameof(number));
            Owner = owner ?? throw new ArgumentNullException(nameof(owner));
            if (creditLine < 0) throw new ArgumentOutOfRangeException(nameof(creditLine), "La ligne de crédit ne peut pas être négative.");

            Number = number;
            _balance = initialBalance;
            CreditLine = creditLine;
        }

        /// <summary>
        /// Dépose une somme sur le compte.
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
        /// Retire une somme du compte. L'opération autorise un découvert jusqu'à la valeur de <see cref="CreditLine"/>.
        /// </summary>
        /// <param name="amount">Montant à retirer (doit être &gt; 0).</param>
        /// <exception cref="ArgumentOutOfRangeException">Si le montant est invalide.</exception>
        /// <exception cref="InvalidOperationException">Si les fonds + ligne de crédit ne couvrent pas le retrait.</exception>
        public void Withdraw(double amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Le montant du retrait doit être strictement positif.");
            lock (_sync)
            {
                var available = _balance + CreditLine;
                if (amount > available) throw new InvalidOperationException("Fonds insuffisants (solde + ligne de crédit).");
                _balance -= amount;
            }
        }
    }
}
