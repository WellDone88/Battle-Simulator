

namespace Battle_Simulator
{
    internal class KennethPlayer
    {
        public String Name { get; set; }
        public int HP { get; set; }
        public int Strength { get; set; }
        public String Item { get; set; }

        public KennethPlayer() 
        {
                Name = "Kenneth";
                HP = 2000;
                Item = "Pillow";

        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Player Name: {this.Name}\nHealth Points: {this.HP}\nItem: {this.Item}");
        }
    }
}
