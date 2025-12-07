using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace ConsolePuissance4
{
    /// <summary>
    /// Classe abstraite représentant une IA
    /// </summary>
    public abstract class IA : Player 
    {
        /// <summary>
        /// Constructeur de la classe IA.
        /// </summary>
        /// <param name="color"> Couleur de la pièce de l'IA.</param>
        public IA()
        {
            this.Pseudo = "IA";
        }
    }
}
