#region Customer Note Results
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.CustomerNotes.DTOs;

public enum CustomerNoteWriteStatus
{
    Success,
    CustomerNotFound,
    NoteNotFound,
    InvalidText
}

public sealed record CustomerNoteWriteResult(
    CustomerNoteWriteStatus Status,
    CustomerNote? Note = null);

public sealed record CustomerNoteListResult(
    bool CustomerExists,
    IReadOnlyList<CustomerNote> Notes);
#endregion
