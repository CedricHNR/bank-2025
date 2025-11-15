using System;

namespace BankApp
{
    /// <summary>
    /// Représente une personne avec prénom, nom et date de naissance.
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Prénom de la personne.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Nom de famille de la personne.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Date de naissance.
        /// </summary>
        public DateTime BirthDate { get; set; }
    }
}
