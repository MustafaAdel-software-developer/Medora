using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedingCategories : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
        @"
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'1', N'', N'Evaluation and Management', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'2', N'1', N'Consultations & Office Visit', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'3', N'2', N'Counseling Services', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'4', N'2', N'Preventive Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'5', N'1', N'Remote Services / Telehealth', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'6', N'', N'Durable Medical Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'7', N'6', N'Enteral and Parenteral Nutrition Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'8', N'6', N'Environmental Control Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'9', N'6', N'Home Oxygen and Respiratory Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'10', N'6', N'Incontinence Supplies', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'11', N'6', N'Infusion Pumps and Supplies', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'12', N'6', N'Monitoring and Diagnostic Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'13', N'6', N'Orthopedic and Prosthetic Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'14', N'6', N'Mobility Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'15', N'6', N'Patient Lifts and Transfer Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'16', N'6', N'Safety Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'17', N'6', N'Wound Care Equipment', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'18', N'', N'Laboratory', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'19', N'18', N'Clinical Chemistry', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'20', N'18', N'Clinical Pharmacology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'21', N'18', N'Endocrinology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'22', N'18', N'Hematology and Coagulation', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'23', N'18', N'Immunology and Serology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'24', N'18', N'Microbiology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'25', N'18', N'Molecular Diagnostics and Genetics', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'26', N'18', N'Multi-test Laboratory Panels', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'27', N'18', N'Pathology and Histology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'28', N'27', N'Cytology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'29', N'27', N'Histology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'30', N'18', N'Point-of-Care Testing', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'31', N'18', N'Toxicology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'32', N'18', N'Urinalysis', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'33', N'', N'Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'34', N'33', N'Allergy and Immunology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'35', N'33', N'Anesthesiology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'36', N'33', N'Cardiology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'37', N'33', N'Dermatology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'38', N'33', N'Emergency Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'39', N'33', N'Endocrinology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'40', N'33', N'Family Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'41', N'33', N'Gastroenterology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'42', N'33', N'Geriatrics', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'43', N'33', N'Hematology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'44', N'33', N'Infectious Disease', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'45', N'33', N'Internal Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'46', N'33', N'Nephrology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'47', N'33', N'Neurology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'48', N'33', N'Obstetrics and Gynecology (OB/GYN)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'49', N'33', N'Occupational Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'50', N'33', N'Oncology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'51', N'33', N'Ophthalmology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'52', N'33', N'Orthopedics', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'53', N'33', N'Palliative Care and Hospice Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'54', N'33', N'Pediatrics', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'55', N'33', N'Physical Medicine and Rehabilitation (PM&R)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'56', N'33', N'Psychiatry', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'57', N'33', N'Pulmonology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'58', N'33', N'Rheumatology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'59', N'', N'Radiology', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'60', N'59', N'Computerized Tomography (CT)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'61', N'60', N'Cardiac CT', N'Specialized CT for imaging the heart, coronary arteries, and evaluating calcium scoring.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'62', N'60', N'CT Angiography (CTA)', N'Imaging of blood vessels after the injection of contrast material, used to assess arteries and veins.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'63', N'60', N'Low-Dose CT', N'Used for specific purposes such as lung cancer screening with reduced radiation exposure.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'64', N'59', N'Dual-energy X-ray absorptiometry (DXA)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'65', N'59', N'Fluoroscopy and Contrast Studies', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'66', N'65', N'Gastrointestinal Studies', N'Barium swallows, enemas, and upper GI series to assess the digestive tract.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'67', N'65', N'Arthrography', N'Joint imaging with contrast injection, often used for shoulders, hips, or knees.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'68', N'65', N'Hysterosalpingography', N'Used to evaluate the uterus and fallopian tubes, often in infertility workup.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'69', N'65', N'Myelography', N'Imaging of the spinal cord using contrast, especially for patients unable to undergo MRI.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'70', N'59', N'Interventional Radiology (IR)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'71', N'70', N'Vascular Interventions', N'Procedures involving blood vessels, such as angioplasty, stenting, and embolization.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'72', N'70', N'Non-Vascular Interventions', N'Includes procedures like biopsies, drainages, and tumor ablations.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'73', N'70', N'Chemoembolizations', N'Delivery of chemotherapy particles directly to tumors.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'74', N'70', N'Image-Guided Biopsies', N'Using imaging to guide needle biopsies for sampling tissues, such as liver or breast biopsies.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'75', N'70', N'Radiofrequency Ablations (RFA) and Cryoablations', N'Minimally invasive treatments for tumors using heat or cold.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'76', N'70', N'Radioembolizations', N'Delivery of radioactive particles directly to tumors.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'77', N'59', N'Magnetic Resonance Imaging (MRI)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'78', N'77', N'Cardiac MRI', N'Detailed imaging of the heart and its structures for conditions like cardiomyopathies.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'79', N'77', N'Functional MRI (fMRI)', N'Measures brain activity by detecting changes in blood flow; used in neuroscience and brain mapping.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'80', N'77', N'Magnetic Resonance Angiography (MRA)', N'Non-invasive imaging of blood vessels, used for evaluating vascular conditions.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'81', N'77', N'Magnetic Resonance Spectroscopy (MRS)', N'Analyzes chemical composition within tissues, useful in studying metabolic changes in tumors and brain disorders.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'82', N'59', N'Molecular Imaging', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'83', N'82', N'PET/CT', N'Combines PET�s metabolic imaging with CT�s anatomical detail, providing a comprehensive view of tumor location and activity.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'84', N'82', N'SPECT/CT', N'Combines functional SPECT imaging with CT for precise anatomical localization.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'85', N'82', N'Targeted Molecular Probes', N'Use of radiolabeled compounds that bind specifically to cellular receptors or molecules.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'86', N'59', N'Nuclear Medicine', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'87', N'86', N'Positron emission tomography (PET)', N'Imaging using radioactive tracers to assess metabolic processes, commonly used in cancer diagnosis and staging.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'88', N'86', N'Single Photon Emission Computed Tomography (SPECT)', N'Provides 3D imaging for blood flow and functional imaging of organs.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'89', N'59', N'Optical Imaging (Endoscopy)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'90', N'59', N'Radiography (X-Ray)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'91', N'90', N'Dental Radiography', N'X-rays used for dental assessments, such as intraoral and panoramic views.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'92', N'90', N'Fluoroscopy', N'Real-time X-ray imaging used during diagnostic and therapeutic procedures (e.g., barium studies, cardiac catheterization).')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'93', N'90', N'Mammography', N'Specialized X-ray for breast imaging, used for breast cancer screening and diagnosis.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'94', N'59', N'Sonography (Ultrasound)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'95', N'94', N'Doppler Ultrasound', N'Measures blood flow through vessels; used for evaluating blood clots, arterial stenosis, and other vascular conditions.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'96', N'94', N'Echocardiography', N'Heart ultrasound used to assess cardiac structure and function.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'97', N'94', N'Endoscopic Ultrasound (EUS)', N'Combines endoscopy and ultrasound to visualize structures near the gastrointestinal tract.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'98', N'94', N'Obstetric Ultrasound', N'Imaging used during pregnancy to monitor fetal development.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'99', N'59', N'Radiation Oncology (Therapeutic Radiology)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'100', N'99', N'Brachytherapy', N'Involves placing radioactive sources inside or near the tumor.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'101', N'99', N'External Beam Radiation Therapy (EBRT)', N'Uses high-energy X-rays or protons to treat tumors.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'102', N'99', N'Proton Therapy', N'Uses protons for targeted radiation treatment, minimizing damage to surrounding tissues.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'103', N'99', N'Stereotactic Radiosurgery (SRS)', N'Highly precise radiation treatments for brain and body tumors.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'104', N'99', N'Stereotactic Body Radiotherapy (SBRT)', N'Highly precise radiation treatments for brain and body tumors.')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'105', N'59', N'Thermography', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'106', N'', N'Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'107', N'106', N'Bariatric Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'108', N'106', N'Dermatological Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'109', N'106', N'Endocrine Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'110', N'106', N'General Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'111', N'106', N'Gynecological Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'112', N'106', N'Cardiovascular Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'113', N'106', N'Colorectal Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'114', N'106', N'Maxillofacial Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'115', N'106', N'Neurological Surgery (Neurosurgery)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'116', N'106', N'Ophthalmic Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'117', N'106', N'Otolaryngology Surgery (ENT)', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'118', N'106', N'Orthopedic Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'119', N'106', N'Pediatric Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'120', N'106', N'Plastic and Reconstructive Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'121', N'106', N'Thoracic Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'122', N'106', N'Transplant Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'123', N'106', N'Trauma Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'124', N'106', N'Urological Surgery', N'')
GO
INSERT Into [Categories] ([Key], [ParentId], [Name], [Description]) VALUES (N'125', N'106', N'Vascular Surgery', N'')
GO
");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE FROM [Categories]");
        }
    }
}
