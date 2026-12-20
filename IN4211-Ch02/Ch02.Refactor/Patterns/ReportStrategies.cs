using System.Text;
using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns;

public class ConsoleReportStrategy : IReportStrategy
{
    public string Generate(IReadOnlyList<Club> clubs, IClubRepository repository)
    {
        var sb = new StringBuilder();
        foreach (var club in clubs)
        {
            var count = repository.GetMembersByClub(club.Id).Count;
            sb.AppendLine($"Club: {club.Name} | Members: {count}");
        }
        return sb.ToString();
    }
}

public class CsvReportStrategy : IReportStrategy
{
    public string Generate(IReadOnlyList<Club> clubs, IClubRepository repository)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ClubId,ClubName,MemberCount");
        foreach (var club in clubs)
        {
            var count = repository.GetMembersByClub(club.Id).Count;
            sb.AppendLine($"{club.Id},\"{club.Name}\",{count}");
        }
        return sb.ToString();
    }
}