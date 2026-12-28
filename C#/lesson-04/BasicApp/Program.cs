var score = 85;

var rank = score switch
{
    <= 0 or >= 100 => "無効な点数です",
    >= 90 =>"A",
    >= 80 => "B",
    >= 70 => "C",
    _ => "F"
};

Console.WriteLine($"点数：{score},評価：{rank}");