using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsolePuissance4;
using System.Security.Cryptography;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe représentant une IA facile pour le jeu.
    /// Hérite de la classe IA.
    /// </summary>
    public class EasyIA : IA
    {
        /// <summary>
        /// Constructeur de la classe EasyIA.
        /// </summary>
        /// <param name="color"> La couleur de la pièce de l'IA.</param>
        public EasyIA() : base()
        {
        }

        /// <summary>
        /// Fonction pour choisir une colonne où placer une pièce. (Aléatoire)
        /// </summary>
        public override int ChooseColumn(Board board, IRules rules)
        {
            return RandomNumberGenerator.GetInt32(board.numberColumns);
        }
    }
}
