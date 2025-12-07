using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe représentant les règles du jeu Puissance 4 traditionnelles.
    /// Implemente l'interface IRules.
    /// </summary>
    [DataContract]
    public partial class RegularRules : IRules
    {
        /// <summary>
        /// Compte le nombre de coups joués.
        /// </summary>
        [DataMember]
        private int NbMove {  get; set; }
        /// <summary>
        /// Détermine si la partie a commencé.
        /// </summary>
        private bool HasStarted { get; set; } = false;

        /// <summary>
        /// Permet de savoir si la partie vient d'une partie précédament sauvegarder.
        /// Permet principalement d'éviter les erreur au chargement.
        /// </summary>
        private bool IsSave { get; set; } = false;
        /// <summary>
        /// Indique le joueur courant.
        /// </summary>
        [DataMember]
        private Piece CurrentPlayer { get; set; }
        /// <summary>
        /// Constructeur de la classe RegularRules.
        /// </summary>
        /// <param name="FirstPlayer">Premier joueur à jouer.</param>
        public RegularRules(Piece FirstPlayer)
        {
            this.CurrentPlayer = FirstPlayer;
        }

        /// <summary>
        /// Permet de restaurer la partie en cours à partir d'une sauvegarde.
        /// </summary>
        /// <param name="sc">Source de la sauvegarde.</param>
        [OnDeserialized]
        private void Init(StreamingContext sc = new StreamingContext())
        {
            HasStarted = true;
            IsSave = true;
        }
        /// <summary>
        /// Fonction qui détermine la prochaine pièce à jouer.
        /// </summary>
        /// <returns>la pièce à jouer.</returns>
        public Piece NextMove()
        {
            if (!HasStarted)
            {
                HasStarted = true;
                return Piece.Player1Yellow;
            }
            NbMove++;
            if (IsSave) return FirstMooveSave();
            
            if(CurrentPlayer == Piece.Player1) 
            { 
                CurrentPlayer = Piece.Player2;
                return Piece.Player2Red;
            }
            CurrentPlayer = Piece.Player1;
            return Piece.Player1Yellow;
        }
        /// <summary>
        /// Fonction de calcul du score de la partie.
        /// </summary>
        /// <param name="board">Le plateu de jeu.</param>
        /// <returns>Le score de la partie.</returns>
        public int CalculateScore(Board board)
        {
            return (int)(Math.Exp(Math.Log(board.numberColumns * board.numberRow) - Math.Log(NbMove))*100); // hauteur et lageur pêut être à changer
        }

        /// <summary>
        /// Permet d'éviter les erreur de tours de joueur lors du chargement d'une partie.
        /// </summary>
        /// <returns>Retourne la pièce à jouer</returns>
        public Piece FirstMooveSave()
        {
            IsSave = false;
            if (CurrentPlayer == Piece.Player1)
            {
                return Piece.Player1Yellow;
            }
            return Piece.Player2Red;
        }

    }
}
