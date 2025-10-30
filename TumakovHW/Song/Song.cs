namespace TumakovHW.Song
{
    internal class Song
    {
        private string _name;
        private string _author;
        Song prev;
        public string Name { get { return _name; } set { _name = value; } }
        public string Author { get { return _author; } set { _author = value; } }
        public Song? Prev { get { return prev; } set { prev = value; } }
        public void SetInfo(Song song)
        {
            Console.WriteLine("введите название и автора");
            Name = Console.ReadLine();
            Author = Console.ReadLine();
            Prev = song;
        }
        public string Title()
        {
            return Name + ' ' + Author;
        }
        public bool Equals (object another)
        {
            var anotherSong = another as Song;
            if (another != null)
            {
                return Name == anotherSong.Name && Author == anotherSong.Author;
            }
            else
            {
                return false;
            }
        }
    }
}
