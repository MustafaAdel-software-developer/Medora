namespace MedExchange.Common.Enums
{
    /// <summary>
    /// Represents the property name associated with a file.
    /// </summary>
    public enum FilePropertyName
    {
        None=0,
        /// <summary>
        /// Represents the driver's license file property.
        /// </summary>
        DriverLicense = 1,

        /// <summary>
        /// Represents the passport file property.
        /// </summary>
        Passport = 2,

        /// <summary>
        /// Represents the entity logo file property.
        /// </summary>
        EntityLogo = 3,

        /// <summary>
        /// Represents the selfie image file property.
        /// </summary>
        Selfie = 4,

        UserImage = 5,
        ResultFile = 6,
        PatientInfo = 7,
        PatientAttachment = 8,
        ServiceDocument=9,
        CheckInPass=10,
        Document = 11,
        RemittanceAdviceDocument = 12

    }
}