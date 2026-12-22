using System.ComponentModel.DataAnnotations;
using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Domain.Entities;

namespace EduHub.Application.Members;

/// <summary>Thành viên = người dùng có vai trò Member. Không trả PasswordHash.</summary>
public record MemberDto(Guid Id, string Email, string DisplayName);

public record GetMembersQuery(int Page = 1, int PageSize = 20);

public class GetMembersQueryHandler(IAccountRepository accounts)
{
    public async Task<PagedResult<MemberDto>> HandleAsync(GetMembersQuery query, CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var all = await accounts.ListByRoleAsync(Roles.Member, ct);
        var ordered = all
            .OrderBy(a => a.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var items = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new MemberDto(a.Id, a.Email, a.DisplayName))
            .ToList();

        return new PagedResult<MemberDto>(items, ordered.Count, page, pageSize);
    }
}

public record GetMemberByIdQuery(Guid Id);

public class GetMemberByIdQueryHandler(IAccountRepository accounts)
{
    public async Task<MemberDto?> HandleAsync(GetMemberByIdQuery query, CancellationToken ct = default)
    {
        var account = await accounts.FindByIdAsync(query.Id, ct);
        if (account is null || !account.Roles.Contains(Roles.Member))
            return null;

        return new MemberDto(account.Id, account.Email, account.DisplayName);
    }
}

public record CreateMemberCommand(string Email, string DisplayName, string Password);

public class CreateMemberCommandHandler(IAccountRepository accounts)
{
    public async Task<MemberDto> HandleAsync(CreateMemberCommand cmd, CancellationToken ct = default)
    {
        var result = await accounts.CreateMemberAsync(cmd.Email, cmd.DisplayName, cmd.Password, ct);
        if (!result.Succeeded || result.Account is null)
            throw new ValidationException(string.Join("; ", result.Errors));

        var acc = result.Account;
        return new MemberDto(acc.Id, acc.Email, acc.DisplayName);
    }
}