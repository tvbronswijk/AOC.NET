namespace AOC23
{
    internal class Day02 : BaseDay
    {
        private readonly IEnumerable<string> _input;

        public Day02()
        {
            _input = FileReader.ReadAllLines(InputFilePath);
        }

        public override ValueTask<string> Solve_1()
            => ValueTask.FromResult(_input
                .Select(line =>
                {
                    var colonIndex = line.IndexOf(':');
                    var game = line.Substring(0, colonIndex);
                    var id = int.Parse(game.Substring(5, colonIndex - 5));
                    var sets = line.Substring(colonIndex + 1, line.Length - colonIndex - 1).Split(';');
                    return new
                    {
                        Id = id,
                        Sets = sets.Select(set =>
                        {
                            return set;
                        })
                    };
                }).Skip(50).FirstOrDefault()!.Id.ToString());

        public override ValueTask<string> Solve_2() => new();
    }
}
