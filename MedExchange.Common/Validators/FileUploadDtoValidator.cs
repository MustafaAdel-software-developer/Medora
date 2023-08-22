namespace MedExchange.Common.Validators;

public class FileUploadDtoValidator : AbstractValidator<FileUploadDto>
{
    public FileUploadDtoValidator()
    {
        RuleFor(f => f.FileDetails)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.FileDetails))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.FileDetails))
                    .Must(BeValidFileSize).WithMessage(ValidationMessages.FileSize)
                    .Must(BeValidFileExtension).WithMessage(ValidationMessages.InvalidExtension);
        RuleFor(f => f.FileType)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.FileType))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.FileType));
        RuleFor(f => f.FilePropertyName)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.FilePropertyName))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.FilePropertyName));

    }

    private bool BeValidFileSize(IFormFile file)
    {
        if (file == null || file.Length <= 0)
            return false;

        var maxSize = 120 * 1024 * 1024;
        return file.Length > 0 && file.Length <= maxSize;
    }

    private bool BeValidFileExtension(IFormFile file)
    {
        if (file == null)
            return true;

        var extension = file.ContentType;
        var allowedExtensions = new[] {
          "image/png",
          "application/pdf",
          "image/jpeg",
          "image/gif",
          "image/tiff",
          "application/dicom",
          "text/csv",
          "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
          "image/svg+xml",
          "text/plain",
          "application/msword",
          "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };

        return allowedExtensions.Contains(extension);
    }
}