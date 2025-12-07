using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe représentant un score dans le jeu Puissance 4.
    /// Implémente l'interface IEquatable<Score> pour permettre la comparaison de scores.
    /// </summary>
    [DataContract(Name="score")]
    public class Score : IEquatable<Score>
    {
        /// <summary>
        /// Obtient ou définit le nombre de points associés au score.
        /// </summary>
        
        [DataMember(Name ="score")]
        public int Points { get; internal set; }

        /// <summary>
        /// Obtient ou définit le nom du joueur associé au score.
        /// </summary>
        [DataMember(Name ="name")]
        public string Player { get; internal set; }

        /// <summary>
        /// Obtient ou définit la date à laquelle le score a été enregistré.
        /// </summary>
        [DataMember]
        public DateTime Date { get; internal set; }

        /// <summary>
        /// Initialise une nouvelle instance de la classe Score avec un nombre de points et un joueur donnés.
        /// </summary>
        /// <param name="points">Le nombre de points du score.</param>
        /// <param name="player">Le nom du joueur. Si null, "Unknown" est utilisé.</param>
        public Score(int points, string? player)
        {
            Points = points;
            player ??= "Unknown";
            Player = player;
            Date = DateTime.Now;
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe Score en copiant un score existant.
        /// </summary>
        /// <param name="score">Le score à copier.</param>
        public Score(Score score)
        {
            Points = score.Points;
            Player = score.Player;
            Date = score.Date;
        }

        /// <summary>
        /// Retourne une chaîne représentant l'objet Score.
        /// </summary>
        /// <returns>Chaîne formatée contenant le joueur, les points et la date.</returns>
        public override string ToString()
        {
            return $"Player : {Player}; Points : {Points}; Date : {Date}";
        }

        /// <summary>
        /// Indique si le score actuel est égal à un autre score donné.
        /// </summary>
        /// <param name="other">L'autre score à comparer.</param>
        /// <returns>true si les scores sont identiques, sinon false.</returns>
        public bool Equals(Score? other)
        {
            if (ReferenceEquals(other, null)) return false;
            if (ReferenceEquals(this, other)) return true;
            if (DateTime.Compare(Date, other.Date) != 0) return false;
            return Points == other.Points && Player.Equals(other.Player);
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

            return Equals(obj as Score);
        }

        /// <summary>
        /// Retourne le code de hachage de cette instance.
        /// </summary>
        /// <returns>Code de hachage basé sur les propriétés Points, Player et Date.</returns>
        public override int GetHashCode()
        {
            return Points.GetHashCode() ^ Player.GetHashCode() ^ Date.GetHashCode();
        }
    }
}
