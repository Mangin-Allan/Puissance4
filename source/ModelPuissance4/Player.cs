using ConsolePuissance4;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe abstraite représentant un joueur dans le jeu Puissance 4.
    /// </summary>
    [DataContract, KnownType(typeof(Human)), KnownType(typeof(EasyIA)), KnownType(typeof(MediumIA)), KnownType(typeof(HardIA))]
    public abstract class Player : INotifyPropertyChanged, IEquatable<Player>
    {
        /// <summary>
        /// Représente le pseudo du joueur.
        /// </summary>
        [DataMember]
        public System.String? Pseudo
        {
            get
            {
                return pseudo;
            }
            set
            {
                if(value == pseudo)
                {
                    return;
                }
                pseudo = value;
                OnPropertyChanged();
            }
        }
        private System.String? pseudo;

        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Liste des éventuels paramètre que une application aurait besoin de se souvenir.
        /// Est uniquement dédié à l'utilisation par une app exterieur, n'est pas utilisé par le model.
        /// </summary>
        [DataMember]
        public Dictionary<string, string> OtherInfo { get; private set; } = new Dictionary<string, string>();
        /// Methode abstraite pour choisir une colonne sur le plateau de jeu.
        /// </summary>
        /// <param name="board">Plateau de jeu actuel.</param>
        /// <param name="rules">Mode de jeu actuel.</param>
        /// <returns>La colonne choisie.</returns>
        public abstract int ChooseColumn(Board board, IRules rules);


        /// <summary>
        /// Redéfinition du protocole d'égalité
        /// </summary>
        /// <param name="other">joueur su lequel faire la comparaison</param>
        /// <returns>Ture si se sont les même, sinon false</returns>
        public bool Equals(Player? other)
        {
            if (ReferenceEquals(other, null)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Pseudo == other.Pseudo;
        }

        /// <summary>
        /// Détermine si l'objet spécifié est égal à l'objet Score actuel.
        /// </summary>
        /// <param name="obj">Objet à comparer.</param>
        /// <returns>true si les objets sont égaux, sinon false.</returns>
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (GetType() != obj.GetType()) return false;

            return Equals(obj as Player);
        }

        /// <summary>
        /// Redéfinition du protocole de hashage
        /// </summary>
        /// <returns>Le hash de Player</returns>
        public override int GetHashCode()
        {
            return Pseudo.GetHashCode();
        }


    }
}
