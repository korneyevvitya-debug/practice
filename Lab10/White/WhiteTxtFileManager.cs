using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10.White
{
    public class WhiteTxtFileManager : IWhiteSerializer
    {
        private string _name;
        public string Name => _name;
        private string _extantion;
        public string Extantion => _extantion;
        public WhiteTxtFileManager(string name, string something = "txt") {
            _name = name;
            _extantion = something;
        }
        public void Serialize(Lab9.White.White obj)
        {
            var folder = Directory.GetCurrentDirectory();

            folder = Directory.GetParent(folder).Parent.Parent.FullName;

            // рабочий стол
            folder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            var filePath = Path.Combine(folder, Name);
            filePath += "." + Extantion;

            File.Create(filePath);

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("Type", obj.GetType().Name);
            dict.Add("Input", obj.Input);
            var d = dict.ToArray();
            string[] lines = new string [dict.Count];
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = d[i].Key + ":" + d[i].Value;// + Environment.NewLine;
            }
            lines[0] = "Type:" + obj.GetType().Name;// + Environment.NewLine;
            lines[1] = "Input:" + obj.Input;// + Environment.NewLine;
            File.WriteAllLines(filePath, lines);

            var str = File.ReadAllText(filePath);

            lines  = File.ReadAllLines(filePath);
            
            var pair = lines[0].Split(":", 2, StringSplitOptions.RemoveEmptyEntries);
            var input = lines[1].Split(":", 2, StringSplitOptions.RemoveEmptyEntries);

            if (pair[0] == "Type")
            {
                switch (pair[1])
                {
                    case "Task1": break;
                    case "Task2": break;
                }
            }
        }
    }
}
