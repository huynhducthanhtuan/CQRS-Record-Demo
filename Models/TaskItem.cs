using System;

namespace CQRSRecordDemo.Models;

public record TaskItem(Guid Id, string Name, string Description, string Assignee, string Reviewer, DateTime Deadline);
