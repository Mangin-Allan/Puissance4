using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace ModelPuissance4
{


    /// <summary>
    /// CLasse représentant un joueur humain dans le jeu Puissance 4.
    /// Hérite de la classe Player.
    /// </summary>

    [DataContract]
    public class Human : Player
    {
        /// <summary>
        /// Compte le pseudo du joueur.
        /// </summary>
        static int nbPlayer = 1;

        /// <summary>
        /// Délégué qui permet d'appeler une class qui retoure un int, il sert à savoir quel colone le jouer joue. Ce comportement est définit par l'utilisateur
        /// </summary>
        /// <returns></returns>
        public delegate int Choosing();

        /// <summary>
        /// Se connecter a partir du partron du délégué Choosing. Il doit renvoyer la colone choisis par le joueur.
        /// </summary>
        public Choosing? choosing;

        /// <summary>
        /// Constructeur de la classe Human.
        /// </summary>
        /// <param name="pseudo">Donne le pseudo du joueur.</param>
        public Human(string pseudo)
        {
            if(string.IsNullOrWhiteSpace(pseudo))
            {
                throw new ArgumentException("Le pseudo ne peut pas être vide ou null.");
            }
            Pseudo = pseudo;
            nbPlayer++;
        }

        /// <summary>
        /// Constructeur par défaut de la classe Human.
        /// Donne un pseudo par défaut au joueur Sous la forme "Joueur x" où x est le numéro du joueur.
        /// </summary>
        public Human()
        {
            Pseudo = $"Joueur {nbPlayer}";
            nbPlayer++;
        }
        /// <summary>
        /// Méthode pour choisir une colonne sur le plateau de jeu.
        /// </summary>
        /// <param name="board">Le plateau de jeu actuel.</param>
        /// <param name="rules">Le mode de jeu actuel.</param>
        /// <returns>la colonne choisie ou rappelle la méthode si la colonne n'est pas valide.</returns
        public  override int ChooseColumn(Board board, IRules rules) 
        {
            if (choosing == null)
                return 0;

            return choosing.Invoke();
        }
        
    }
}
