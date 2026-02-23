namespace Assignment3.Classes
{
    public class WordsCounter
    {
        public string Input { get; set; }


        public string Process()
        {
            //string input = Console.ReadLine();
            Input = Input.Trim().ToLower();

            Dictionary<char, int> counterChar = new();
            foreach (var item in Input)
            {
                if (counterChar.ContainsKey(item))
                {
                    counterChar[item]++;
                }
                else
                {
                    counterChar.Add(item, 1);
                }
            }

            foreach (var item in counterChar)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }

            return Input;
        }
    }

}