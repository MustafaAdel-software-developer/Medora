namespace MedExchange.DAL.Migrations
{
    public partial class SeedingLabCptCodesToMedxDatabase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
          INSERT [CptCodes] ([CPTCode], [CriticalMod], [Description], [FriendlyFull], [FriendlyShort]) VALUES
            (N'82977', NULL, N'Glutamyl transferase, gamma (GGT)',N'Measurement of the gamma-glutamyltransferase enzyme, typically in a serum or plasma specimen.',N'Gamma-Glutamyl Transferase (GGT)'),
            (N'84075', NULL, N'Phosphatase, alkaline',N'Measurement of alkaline phosphatase levels in a serum sample using laboratory methods, primarily used to assess liver and bone health.',N'Alkaline Phosphatase (ALP)'),
            (N'82330', NULL, N'Ionized calcium test',N'Measurement of the amount of free calcium ions present in a blood sample',N'Calcium'),
            (N'82465', NULL, N'Cholesterol, serum, total',N'The level of total cholesterol in a patient''s serum or whole blood specimen.',N'Cholesterol'),     
            (N'82575', NULL, N'Creatinine Clearance',N'Measurement of creatinine clearance, a test used to estimate glomerular filtration rate (GFR), a measure of kidney function',N'Creatinine Clearance'),
            (N'82627', NULL, N'Dehydroepiandrosterone sulfate (DHEA-S)',N'Measurment of dehydroepiandrosterone-sulfate (DHEA-S) in the blood, a hormone produced by the adrenal glands used to assess adrenal function and diagnose conditions like adrenal gland disorders or hormonal imbalances.',N'Dehydroepiandrosterone Sulfate (DHEA-S)'),
            (N'82670', NULL, N'Assay of total estradiol (E2) in a serum or plasma sample.',N'Measurment of total estradiol levels in a blood sample, which is a crucial hormone for assessing female and male hormonal status related to fertility or other conditions.',N'Estradiol'),
            (N'83001', NULL, N'Follicle Stimulating Hormone (FSH)',N'Measurement of Follicle Stimulating Hormone (FSH) levels in a serum sample',N'Follicle Stimulating Hormone (FSH)'),
            (N'83718', NULL, N'High-density lipoprotein (HDL) cholesterol',N'Laboratory test that measures high-density lipoprotein (HDL) cholesterol directly in a patient specimen.',N'HDL Cholesterol'),
            (N'86709', NULL, N'Hepatitis A virus (HAV) IgM antibody test.',N'Immunoassay for Hepatitis A virus antibody, IgM. This test helps in diagnosing acute or recent Hepatitis A infections.',N'Hepatitis A IgM'),
            (N'87340', NULL, N'Detects the presence of the hepatitis B surface antigen (HBsAg)',N'Detection of hepatitis B surface antigen (HBsAg) using an immunoassay technique, such as EIA, ELISA, FIA, or IMCA.',N'Hep B Surface Antigen'),
            (N'87389', NULL, N'Detection of infectious agent antigens by immunoassay technique, specifically for HIV-1 antigen(s) with HIV-1 and HIV-2 antibodies, resulting in a single result',N'This test is used to screen for HIV-1 and HIV-2 infection by detecting both the antigens and antibodies associated with these viruses. The test uses an immunoassay technique, which can include methods like enzyme immunoassay (EIA), enzyme-linked immunosorbent assay (ELISA), fluorescence immunoassay (FIA), or immunochemiluminometric assay (IMCA).',N'HIV Screen'),
            (N'83002', NULL, N'Laboratory analysis of LH levels in a blood sample (serum)',N'Measurement of luteinizing hormone (LH), a gonadotropin, in a serum specimen',N'Luteinizing Hormone (LH)'),
            (N'84144', NULL, N'Immunoassay technique to measure the progesterone levels.',N'Quantitative assay of progesterone, a hormone involved in the menstrual cycle, pregnancy, and embryogenesis',N'Progesterone'),
            (N'84152', NULL, N'Prostate-specific antigen (PSA)',N'The measurement of complexed PSA (cPSA) directly, which is the portion of PSA that is bound to a protein in the blood.',N'Prostate-Specific Antigen (PSA)'),
            (N'84450', NULL, N'Serum glutamic-oxaloacetic transaminase (SGOT)',N'The measurement of aspartate aminotransferase (AST), also known as serum glutamic-oxaloacetic transaminase (SGOT), a lab test using serum or plasma to assess liver, heart, and muscle conditions',N'SGOT'),
            (N'84460', NULL, N'SGPT (Serum Glutamate Pyruvate Transaminase)',N'The procedure for measuring alanine aminotransferase (ALT), also known as SGPT (Serum Glutamate Pyruvate Transaminase), a test used to assess liver function and detect liver damage.',N'SGPT'),
            (N'84270', NULL, N'Sex Hormone Binding Globulin (SHBG)',N'The measurement of Sex Hormone Binding Globulin (SHBG) in a patient''s blood.',N'SHBG'),
            (N'84403', NULL, N'Testosterone Total',N'Laboratory test that determines the total amount of testosterone present in a patient''s blood.',N'Testosterone Total'),
            (N'84155', NULL, N'Total protein, except by refractometry.',N'Laboratory test that measures ''total protein'' in a blood sample, excluding refractometry as the method used for measurement.',N'Total Protein'),
            (N'84478', NULL, N'Triglycerides - Serum triglyceride analysis',N'Laboratory test that measures the amount of triglycerides in a blood sample',N'Triglycerides')
    ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        DELETE FROM [CptCodes]
        WHERE [CPTCode] IN (
            N'82977', N'84075', N'82330', N'82465', N'82575', N'82627', N'82670',
            N'83001', N'83718', N'86709', N'87340', N'87389', N'83002', N'84144',
            N'84152', N'84450', N'84460', N'84270', N'84403', N'84155', N'84478'
        )
    ");
        }
    }
}
