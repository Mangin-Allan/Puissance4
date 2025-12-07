using ConsolePuissance4;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.IO;

namespace ModelPuissance4
{
    /// <summary>
    /// Permet de gérer la persistance d'une partie.
    /// </summary>
    public class GamePersistent : IGameManager
    {
        /// <summary>
        /// Nom du ficher dans lequel persiste la partie.
        /// </summary>
        private const string gameFileName = "Game.xml";

        /// <summary>
        /// Serialiseur qui est en charge de sérializer et désérialiser la sauvegarde.
        /// </summary>
        private DataContractSerializer GameSerializer { get; set; } = new DataContractSerializer(typeof(Game), new[] { typeof(Board), typeof(Player), typeof(IRules), typeof(Human), typeof(IA), typeof(Box), typeof(MediumIA), typeof(EvolutionRules), typeof(RegularRules), typeof(EasyIA), typeof(HardIA) });

        /// <summary>
        /// Permet de charger une partie à partir d'un ficher.
        /// </summary>
        /// <param name="path">Chemain vers le dossier dans lequel sauvegarder la partie.</param>
        /// <returns>la partie sauvegardé.</returns>
        public Game LoadGame(string path)
        {
            var filePath = Path.Combine(path, gameFileName);
            if (!File.Exists(gameFileName))
            {
                return null;
            }
            
            using (Stream stream = File.OpenRead(filePath))
            {
                return GameSerializer.ReadObject(stream) as Game;
            }
        }

        /// <summary>
        /// Permet d'enregister une partie en cours dans un fichier.
        /// </summary>
        /// <param name="game">Partie à sauvegarder.</param>
        /// <param name="path">Chemin dossier dans lequel est contenu le ficher de sauvegarde.</param>
        public void SaveGame(Game game, string path)
        {
            var filePath = Path.Combine(path, gameFileName);
            Console.WriteLine(path);
            XmlWriterSettings settings = new XmlWriterSettings() { Indent = true };
            using (TextWriter tw = File.CreateText(filePath))
            {
                using (XmlWriter writer = XmlWriter.Create(tw, settings))
                {
                    GameSerializer.WriteObject(writer, game);
                }
            }
        }
    }
}
