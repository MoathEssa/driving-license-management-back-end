using DrivingLicenseManagementCenter.Application.Abstractions.DTOs.Dashboard;
using DrivingLicenseManagementCenter.Application.Abstractions.Repositories.EfCore;
using DrivingLicenseManagementCenter.Domain.Entities.Auth.Enums;
using DrivingLicenseManagementCenter.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DrivingLicenseManagementCenter.Infrastructure.Data.Repositories;

public class DashboardRepository(AppDbContext ctx) : IDashboardRepository
{
    public async Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var today = DateTime.UtcNow;
        var thisMonthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var last12MonthsStart = thisMonthStart.AddMonths(-12);

        // ── KPIs ──────────────────────────────────────────────────────────
        var totalPeople              = await ctx.People.CountAsync(ct);
        var totalActiveUsers         = await ctx.Users.CountAsync(u => u.IsActive, ct);
        var totalDrivers             = await ctx.Drivers.CountAsync(ct);
        var totalActiveLicenses      = await ctx.Licenses.CountAsync(l => l.IsActive, ct);
        var totalExpiredLicenses     = await ctx.Licenses
                                           .CountAsync(l => l.IsActive && l.ExpirationDate < today, ct);
        var totalActiveIntlLicenses  = await ctx.InternationalLicenses.CountAsync(l => l.IsActive, ct);
        var totalApplications        = await ctx.Applications.CountAsync(ct);
        var applicationsThisMonth    = await ctx.Applications
                                           .CountAsync(a => a.ApplicationDate >= thisMonthStart, ct);
        var totalTestsTaken          = await ctx.Tests.CountAsync(ct);
        var totalTestsPassed         = await ctx.Tests.CountAsync(t => t.TestResult, ct);
        var currentlyDetained        = await ctx.DetainedLicenses.CountAsync(d => !d.IsReleased, ct);

        var totalFineFees = await ctx.DetainedLicenses.AnyAsync(ct)
            ? await ctx.DetainedLicenses.SumAsync(d => d.FineFees, ct) : 0m;

        var totalFees = await ctx.Applications
            .Where(a => a.ApplicationStatus == ApplicationStatus.Completed)
            .SumAsync(a => (decimal?)a.PaidFees, ct) ?? 0m;

        var feesThisMonth = await ctx.Applications
            .Where(a => a.ApplicationStatus == ApplicationStatus.Completed
                     && a.ApplicationDate >= thisMonthStart)
            .SumAsync(a => (decimal?)a.PaidFees, ct) ?? 0m;

        var kpis = new DashboardKpiDto(
            totalPeople, totalActiveUsers, totalDrivers,
            totalActiveLicenses, totalExpiredLicenses, totalActiveIntlLicenses,
            totalApplications, applicationsThisMonth,
            totalTestsTaken, totalTestsPassed,
            currentlyDetained, totalFineFees,
            totalFees, feesThisMonth);

        // ── Applications by type ──────────────────────────────────────────
        var rawByType = await ctx.ApplicationTypes
            .Select(at => new
            {
                at.ApplicationTypeId,
                at.ApplicationTypeTitle,
                Total     = at.Applications.Count,
                Completed = at.Applications.Count(a => a.ApplicationStatus == ApplicationStatus.Completed),
                Cancelled = at.Applications.Count(a => a.ApplicationStatus == ApplicationStatus.Cancelled),
                Pending   = at.Applications.Count(a => a.ApplicationStatus == ApplicationStatus.New),
                TotalFees = at.Applications.Sum(a => (decimal?)a.PaidFees) ?? 0m,
            })
            .OrderBy(a => a.ApplicationTypeId)
            .ToListAsync(ct);

        var applicationsByType = rawByType
            .Select(a => new ApplicationByTypeDto(
                a.ApplicationTypeId, a.ApplicationTypeTitle,
                a.Total, a.Completed, a.Cancelled, a.Pending, a.TotalFees))
            .ToList();

        // ── Applications by status ────────────────────────────────────────
        var rawByStatus = await ctx.Applications
            .GroupBy(a => a.ApplicationStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var applicationsByStatus = rawByStatus
            .Select(s => new ApplicationByStatusDto(
                (int)s.Status,
                s.Status == ApplicationStatus.New       ? "New"
                : s.Status == ApplicationStatus.Completed ? "Completed"
                : "Cancelled",
                s.Count))
            .OrderBy(s => s.Status)
            .ToList();

        // ── Monthly trend (last 13 months) ────────────────────────────────
        var rawMonthly = await ctx.Applications
            .Where(a => a.ApplicationDate >= last12MonthsStart)
            .GroupBy(a => new { a.ApplicationDate.Year, a.ApplicationDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Total     = g.Count(),
                Completed = g.Count(x => x.ApplicationStatus == ApplicationStatus.Completed),
                Fees      = g.Sum(x => (decimal?)x.PaidFees) ?? 0m,
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync(ct);

        var monthlyTrend = rawMonthly
            .Select(m => new MonthlyTrendDto(
                m.Year, m.Month,
                $"{m.Year}-{m.Month:D2}",
                m.Total, m.Completed, m.Fees))
            .ToList();

        // ── Test pass rates ───────────────────────────────────────────────
        var rawTestRates = await ctx.TestTypes
            .Select(tt => new
            {
                tt.TestTypeId,
                tt.TestTypeTitle,
                Total  = tt.TestAppointments.Count(ta => ta.Test != null),
                Passed = tt.TestAppointments.Count(ta => ta.Test != null && ta.Test.TestResult),
                Failed = tt.TestAppointments.Count(ta => ta.Test != null && !ta.Test.TestResult),
            })
            .OrderBy(t => t.TestTypeId)
            .ToListAsync(ct);

        var testPassRates = rawTestRates
            .Select(t => new TestPassRateDto(
                t.TestTypeId, t.TestTypeTitle,
                t.Total, t.Passed, t.Failed,
                t.Total == 0 ? 0m : Math.Round((decimal)t.Passed * 100m / t.Total, 1)))
            .ToList();

        // ── Licenses by class ─────────────────────────────────────────────
        var rawByClass = await ctx.LicenseClasses
            .Select(lc => new
            {
                lc.LicenseClassId,
                lc.ClassName,
                Total     = lc.Licenses.Count,
                Active    = lc.Licenses.Count(l => l.IsActive),
                TotalFees = lc.Licenses.Sum(l => (decimal?)l.PaidFees) ?? 0m,
            })
            .OrderBy(l => l.LicenseClassId)
            .ToListAsync(ct);

        var licensesByClass = rawByClass
            .Select(l => new LicenseByClassDto(
                l.LicenseClassId, l.ClassName, l.Total, l.Active, l.TotalFees))
            .ToList();

        // ── Licenses by issue reason ──────────────────────────────────────
        var rawByReason = await ctx.Licenses
            .GroupBy(l => l.IssueReason)
            .Select(g => new
            {
                Reason    = g.Key,
                Count     = g.Count(),
                TotalFees = g.Sum(x => (decimal?)x.PaidFees) ?? 0m,
            })
            .ToListAsync(ct);

        var licensesByReason = rawByReason
            .Select(r => new LicenseByIssueReasonDto(
                (int)r.Reason,
                r.Reason == IssueReason.FirstTime            ? "First Time"
                : r.Reason == IssueReason.Renew              ? "Renewal"
                : r.Reason == IssueReason.ReplacementForDamaged ? "Replacement – Damaged"
                : "Replacement – Lost",
                r.Count, r.TotalFees))
            .OrderBy(r => r.IssueReason)
            .ToList();

        // ── Detain stats ──────────────────────────────────────────────────
        var detainTotal      = await ctx.DetainedLicenses.CountAsync(ct);
        var detainReleased   = await ctx.DetainedLicenses.CountAsync(d => d.IsReleased, ct);

        var detainCollected = await ctx.DetainedLicenses
            .Where(d => d.IsReleased)
            .SumAsync(d => (decimal?)d.FineFees, ct) ?? 0m;

        var detainPending = await ctx.DetainedLicenses
            .Where(d => !d.IsReleased)
            .SumAsync(d => (decimal?)d.FineFees, ct) ?? 0m;

        var detainStats = new DetainStatsDto(
            detainTotal, currentlyDetained, detainReleased,
            totalFineFees, detainCollected, detainPending);

        return new DashboardDto(
            kpis, applicationsByType, applicationsByStatus, monthlyTrend,
            testPassRates, licensesByClass, licensesByReason, detainStats);
    }
}
