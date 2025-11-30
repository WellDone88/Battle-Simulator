
namespace Battle_Simulator
{
    internal class JuliaBoss
    {
        public String Name { get; set; }
        public int HP { get; set; }
        public int Strength { get; set; }
        public String Item { get; set; }

        public JuliaBoss()
        {
                this.Name = "Julia";
                this.HP = 2000;
                this.Item = "Frying Pan";
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Boss Name: {this.Name}\nHealth Points: { this.HP}\n item: { this.Item}");
        }
    }
}
