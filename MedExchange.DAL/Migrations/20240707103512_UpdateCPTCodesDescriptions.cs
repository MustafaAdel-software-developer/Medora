using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateCPTCodesDescriptions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [CptCodes] 
                Set [Description] = 'Biopsy, breast, with placement of breast localization device(s) (eg, clip, metallic pellet), when performed, and imaging of the biopsy specimen, when performed, percutaneous; each additional lesion, including stereotactic guidance (List separately in addition to code for primary procedure)'
                Where [CPTCode] = '19082';
                
                UPDATE [CptCodes] 
                Set [Description] = 'Biopsy, breast, with placement of breast localization device(s) (eg, clip, metallic pellet), when performed, and imaging of the biopsy specimen, when performed, percutaneous; each additional lesion, including ultrasound guidance (List separately in addition to code for primary procedure)'
                Where [CPTCode] = '19084';

UPDATE [CptCodes] 
Set [Description] = 'Biopsy, breast, with placement of breast localization device(s) (eg, clip, metallic pellet), when performed, and imaging of the biopsy specimen, when performed, percutaneous; each additional lesion, including magnetic resonance guidance (List separately in addition to code for primary procedure)'
Where [CPTCode] = '19086';

UPDATE [CptCodes] 
Set [Description] = 'Percutaneous vertebroplasty (bone biopsy included when performed), 1 vertebral body, unilateral or bilateral injection, inclusive of all imaging guidance; each additional cervicothoracic or lumbosacral vertebral body (List separately in addition to code for primary procedure)'
Where [CPTCode] = '22512';

UPDATE [CptCodes] 
Set [Description] = 'Percutaneous vertebral augmentation, including cavity creation (fracture reduction and bone biopsy included when performed) using mechanical device (eg, kyphoplasty), 1 vertebral body, unilateral or bilateral cannulation, inclusive of all imaging guidance; thoracic'
Where [CPTCode] = '22513';

UPDATE [CptCodes] 
Set [Description] = 'Percutaneous vertebral augmentation, including cavity creation (fracture reduction and bone biopsy included when performed) using mechanical device (eg, kyphoplasty), 1 vertebral body, unilateral or bilateral cannulation, inclusive of all imaging guidance; lumbar'
Where [CPTCode] = '22514';

UPDATE [CptCodes] 
Set [Description] = 'Percutaneous vertebral augmentation, including cavity creation (fracture reduction and bone biopsy included when performed) using mechanical device (eg, kyphoplasty), 1 vertebral body, unilateral or bilateral cannulation, inclusive of all imaging guidance; each additional thoracic or lumbar vertebral body (List separately in addition to code for primary procedure)'
Where [CPTCode] = '22515';

UPDATE [CptCodes] 
Set [Description] = 'Selective catheter placement, arterial system; additional second order, third order, and beyond, abdominal, pelvic, or lower extremity artery branch, within a vascular family (List in addition to code for initial second or third order vessel as appropriate)'
Where [CPTCode] = '36248';

UPDATE [CptCodes] 
Set [Description] = 'Insertion of peripherally inserted central venous catheter (PICC), without subcutaneous port or pump, including all imaging guidance, image documentation, and all associated radiological supervision and interpretation required to perform the insertion; age 5 years or older'
Where [CPTCode] = '36573';

UPDATE [CptCodes] 
Set [Description] = 'Replacement, complete, of a peripherally inserted central venous catheter (PICC), without subcutaneous port or pump, through same venous access, including all imaging guidance, image documentation, and all associated radiological supervision and interpretation required to perform the replacement'
Where [CPTCode] = '36584';

UPDATE [CptCodes] 
Set [Description] = 'Insertion of intravascular vena cava filter, endovascular approach including vascular access, vessel selection, and radiological supervision and interpretation, intraprocedural roadmapping, and imaging guidance (ultrasound and fluoroscopy), when performed'
Where [CPTCode] = '37191';

UPDATE [CptCodes] 
Set [Description] = 'Retrieval (removal) of intravascular vena cava filter, endovascular approach including vascular access, vessel selection, and radiological supervision and interpretation, intraprocedural roadmapping, and imaging guidance (ultrasound and fluoroscopy), when performed'
Where [CPTCode] = '37193';

UPDATE [CptCodes] 
Set [Description] = 'Vascular embolization or occlusion, inclusive of all radiological supervision and interpretation, intraprocedural roadmapping, and imaging guidance necessary to complete the intervention; arterial, other than hemorrhage or tumor (eg, congenital or acquired arterial malformations, arteriovenous malformations, arteriovenous fistulas, aneurysms, pseudoaneurysms)'
Where [CPTCode] = '37242';

UPDATE [CptCodes] 
Set [Description] = 'Exchange of biliary drainage catheter (eg, external, internal-external, or conversion of internal-external to external only), percutaneous, including diagnostic cholangiography when performed, imaging guidance (eg, fluoroscopy), and all associated radiological supervision and interpretation'
Where [CPTCode] = '47536';

UPDATE [CptCodes] 
Set [Description] = 'Removal of biliary drainage catheter, percutaneous, requiring fluoroscopic guidance (eg, with concurrent indwelling biliary stents), including diagnostic cholangiography when performed, imaging guidance (eg, fluoroscopy), and all associated radiological supervision and interpretation'
Where [CPTCode] = '47537';

UPDATE [CptCodes] 
Set [Description] = 'Sclerotherapy of a fluid collection (eg, lymphocele, cyst, or seroma), percutaneous, including contrast injection(s), sclerosant injection(s), diagnostic study, imaging guidance (eg, ultrasound, fluoroscopy) and radiological supervision and interpretation when performed'
Where [CPTCode] = '49185';

UPDATE [CptCodes] 
Set [Description] = 'Insertion of tunneled intraperitoneal catheter (eg, dialysis, intraperitoneal chemotherapy instillation, management of ascites), complete procedure, including imaging guidance, catheter placement, contrast injection when performed, and radiological supervision and interpretation, percutaneous'
Where [CPTCode] = '49418';

UPDATE [CptCodes] 
Set [Description] = 'Repair of anterior abdominal hernia(s) (ie, epigastric, incisional, ventral, umbilical, spigelian), any approach (ie, open, laparoscopic, robotic), initial, including implantation of mesh or other prosthesis when performed, total length of defect(s); less than 3 cm, reducible'
Where [CPTCode] = '49591';

UPDATE [CptCodes] 
Set [Description] = 'Placement of ureteral stent, percutaneous, including diagnostic nephrostogram and/or ureterogram when performed, imaging guidance (eg, ultrasound and/or fluoroscopy), and all associated radiological supervision and interpretation; new access, without separate nephrostomy catheter'
Where [CPTCode] = '50694';

UPDATE [CptCodes] 
Set [Description] = 'Infratemporal pre-auricular approach to middle cranial fossa (parapharyngeal space, infratemporal and midline skull base, nasopharynx), with or without disarticulation of the mandible, including parotidectomy, craniotomy, decompression and/or mobilization of the facial nerve and/or petrous carotid artery'
Where [CPTCode] = '61590';

UPDATE [CptCodes] 
Set [Description] = 'Infratemporal post-auricular approach to middle cranial fossa (internal auditory meatus, petrous apex, tentorium, cavernous sinus, parasellar area, infratemporal fossa) including mastoidectomy, resection of sigmoid sinus, with or without decompression and/or mobilization of contents of auditory canal or petrous carotid artery'
Where [CPTCode] = '61591';

UPDATE [CptCodes] 
Set [Description] = 'Injection(s), of diagnostic or therapeutic substance(s) (eg, anesthetic, antispasmodic, opioid, steroid, other solution), not including neurolytic substances, including needle or catheter placement, interlaminar epidural or subarachnoid, cervical or thoracic; with imaging guidance (ie, fluoroscopy or CT)'
Where [CPTCode] = '62321';

UPDATE [CptCodes] 
Set [Description] = 'Injection(s), of diagnostic or therapeutic substance(s) (eg, anesthetic, antispasmodic, opioid, steroid, other solution), not including neurolytic substances, including needle or catheter placement, interlaminar epidural or subarachnoid, lumbar or sacral (caudal); with imaging guidance (ie, fluoroscopy or CT)'
Where [CPTCode] = '62323';

UPDATE [CptCodes] 
Set [Description] = '3D rendering with interpretation and reporting of computed tomography, magnetic resonance imaging, ultrasound, or other tomographic modality with image postprocessing under concurrent supervision; not requiring image postprocessing on an independent workstation'
Where [CPTCode] = '76376';

UPDATE [CptCodes] 
Set [Description] = '3D rendering with interpretation and reporting of computed tomography, magnetic resonance imaging, ultrasound, or other tomographic modality with image postprocessing under concurrent supervision; requiring image postprocessing on an independent workstation'
Where [CPTCode] = '76377';

UPDATE [CptCodes] 
Set [Description] = 'Ultrasound guidance for vascular access requiring ultrasound evaluation of potential access sites, documentation of selected vessel patency, concurrent realtime ultrasound visualization of vascular needle entry, with permanent recording and reporting (List separately in addition to code for primary procedure)'
Where [CPTCode] = '76937';

UPDATE [CptCodes] 
Set [Description] = 'Fluoroscopic guidance for central venous access device placement, replacement (catheter only or complete), or removal (includes fluoroscopic guidance for vascular access and catheter manipulation, any necessary contrast injections through access site or catheter with related venography radiologic supervision and interpretation, and radiographic documentation of final catheter position) (List separately in addition to code for primary procedure)'
Where [CPTCode] = '77001';

UPDATE [CptCodes] 
Set [Description] = 'Basic radiation dosimetry calculation, central axis depth dose calculation, TDF, NSD, gap calculation, off axis factor, tissue inhomogeneity factors, calculation of non-ionizing radiation surface and depth dose, as required during course of treatment, only when prescribed by the treating physician'
Where [CPTCode] = '77300';

UPDATE [CptCodes] 
Set [Description] = 'Radiopharmaceutical localization of tumor, inflammatory process or distribution of radiopharmaceutical agent(s) (includes vascular flow and blood pool imaging, when performed); tomographic (SPECT), single area (eg, head, neck, chest, pelvis) or acquisition, single day imaging'
Where [CPTCode] = '78803';

UPDATE [CptCodes] 
Set [Description] = 'Basic metabolic panel (Calcium, total) This panel must include the following: Calcium, total (82310) Carbon dioxide (bicarbonate) (82374) Chloride (82435) Creatinine (82565) Glucose (82947) Potassium (84132) Sodium (84295) Urea nitrogen (BUN) (84520)'
Where [CPTCode] = '80048';

UPDATE [CptCodes] 
Set [Description] = 'General health panel This panel must include the following: Comprehensive metabolic panel (80053) Blood count, complete (CBC), automated and automated differential WBC count (85025 or 85027 and 85004) OR Blood count, complete (CBC), automated (85027) and appropriate manual differential WBC count (85007 or 85009) Thyroid stimulating hormone (TSH) (84443)'
Where [CPTCode] = '80050';

UPDATE [CptCodes] 
Set [Description] = 'Comprehensive metabolic panel This panel must include the following: Albumin (82040) Bilirubin, total (82247) Calcium, total (82310) Carbon dioxide (bicarbonate) (82374) Chloride (82435) Creatinine (82565) Glucose (82947) Phosphatase, alkaline (84075) Potassium (84132) Protein, total (84155) Sodium (84295) Transferase, alanine amino (ALT) (SGPT) (84460) Transferase, aspartate amino (AST) (SGOT) (84450) Urea nitrogen (BUN) (84520)'
Where [CPTCode] = '80053';

UPDATE [CptCodes] 
Set [Description] = 'Renal function panel This panel must include the following: Albumin (82040) Calcium, total (82310) Carbon dioxide (bicarbonate) (82374) Chloride (82435) Creatinine (82565) Glucose (82947) Phosphorus inorganic (phosphate) (84100) Potassium (84132) Sodium (84295) Urea nitrogen (BUN) (84520)'
Where [CPTCode] = '80069';

UPDATE [CptCodes] 
Set [Description] = 'Hepatic function panel This panel must include the following: Albumin (82040) Bilirubin, total (82247) Bilirubin, direct (82248) Phosphatase, alkaline (84075) Protein, total (84155) Transferase, alanine amino (ALT) (SGPT) (84460) Transferase, aspartate amino (AST) (SGOT) (84450)'
Where [CPTCode] = '80076';

UPDATE [CptCodes] 
Set [Description] = 'Infectious agent detection by nucleic acid (DNA or RNA); respiratory virus (eg, adenovirus, influenza virus, coronavirus, metapneumovirus, parainfluenza virus, respiratory syncytial virus, rhinovirus), includes multiplex reverse transcription, when performed, and multiplex amplified probe technique, multiple types or subtypes, 12-25 targets'
Where [CPTCode] = '87633';

UPDATE [CptCodes] 
Set [Description] = 'Infectious agent detection by nucleic acid (DNA or RNA); severe acute respiratory syndrome coronavirus 2 (SARS-CoV-2) (coronavirus disease [COVID-19]), influenza virus types A and B, and respiratory syncytial virus, multiplex amplified probe technique'
Where [CPTCode] = '87637';

UPDATE [CptCodes] 
Set [Description] = 'Occupational therapy evaluation, low complexity, requiring these components: An occupational profile and medical and therapy history, which includes a brief history including review of medical and/or therapy records relating to the presenting problem; An assessment(s) that identifies 1-3 performance deficits (ie, relating to physical, cognitive, or psychosocial skills) that result in activity limitations and/or participation restrictions; and Clinical decision making of low complexity, which includes an analysis of the occupational profile, analysis of data from problem-focused assessment(s), and consideration of a limited number of treatment options. Patient presents with no comorbidities that affect occupational performance. Modification of tasks or assistance (eg, physical or verbal) with assessment(s) is not necessary to enable completion of evaluation component. Typically, 30 minutes are spent face-to-face with the patient and/or family'
Where [CPTCode] = '97165';

UPDATE [CptCodes] 
Set [Description] = 'Occupational therapy evaluation, moderate complexity, requiring these components: An occupational profile and medical and therapy history, which includes an expanded review of medical and/or therapy records and additional review of physical, cognitive, or psychosocial history related to current functional performance; An assessment(s) that identifies 3-5 performance deficits (ie, relating to physical, cognitive, or psychosocial skills) that result in activity limitations and/or participation restrictions; and Clinical decision making of moderate analytic complexity, which includes an analysis of the occupational profile, analysis of data from detailed assessment(s), and consideration of several treatment options. Patient may present with comorbidities that affect occupational performance. Minimal to moderate modification of tasks or assistance (eg, physical or verbal) with assessment(s) is necessary to enable patient to complete evaluation component. Typically, 45 minutes are spent face-to-face with the patient and/or family.'
Where [CPTCode] = '97166';

UPDATE [CptCodes] 
Set [Description] = 'Occupational therapy evaluation, high complexity, requiring these components: An occupational profile and medical and therapy history, which includes review of medical and/or therapy records and extensive additional review of physical, cognitive, or psychosocial history related to current functional performance; An assessment(s) that identifies 5 or more performance deficits (ie, relating to physical, cognitive, or psychosocial skills) that result in activity limitations and/or participation restrictions; and Clinical decision making of high analytic complexity, which includes an analysis of the patient profile, analysis of data from comprehensive assessment(s), and consideration of multiple treatment options. Patient presents with comorbidities that affect occupational performance. Significant modification of tasks or assistance (eg, physical or verbal) with assessment(s) is necessary to enable patient to complete evaluation component. Typically, 60 minutes are spent face-to-face with the patient and/or family'
Where [CPTCode] = '97167';

UPDATE [CptCodes] 
Set [Description] = 'Self-care/home management training (eg, activities of daily living (ADL) and compensatory training, meal preparation, safety procedures, and instructions in use of assistive technology devices/adaptive equipment) direct one-on-one contact, each 15 minutes'
Where [CPTCode] = '97535';

UPDATE [CptCodes] 
Set [Description] = 'Debridement (eg, high pressure waterjet with/without suction, sharp selective debridement with scissors, scalpel and forceps), open wound, (eg, fibrin, devitalized epidermis and/or dermis, exudate, debris, biofilm), including topical application(s), wound assessment, use of a whirlpool, when performed and instruction(s) for ongoing care, per session, total wound(s) surface area; first 20 sq cm or less'
Where [CPTCode] = '97597';

UPDATE [CptCodes] 
Set [Description] = 'Negative pressure wound therapy (eg, vacuum assisted drainage collection), utilizing durable medical equipment (DME), including topical application(s), wound assessment, and instruction(s) for ongoing care, per session; total wound(s) surface area less than or equal to 50 square centimeters'
Where [CPTCode] = '97605';

UPDATE [CptCodes] 
Set [Description] = 'Negative pressure wound therapy (eg, vacuum assisted drainage collection), utilizing durable medical equipment (DME), including topical application(s), wound assessment, and instruction(s) for ongoing care, per session; total wound(s) surface area greater than 50 square centimeters'
Where [CPTCode] = '97606';

UPDATE [CptCodes] 
Set [Description] = 'Telephone assessment and management service provided by a qualified nonphysician health care professional to an established patient, parent, or guardian not originating from a related assessment and management service provided within the previous 7 days nor leading to an assessment and management service or procedure within the next 24 hours or soonest available appointment; 5-10 minutes of medical discussion'
Where [CPTCode] = '98966';

UPDATE [CptCodes] 
Set [Description] = 'Telephone assessment and management service provided by a qualified nonphysician health care professional to an established patient, parent, or guardian not originating from a related assessment and management service provided within the previous 7 days nor leading to an assessment and management service or procedure within the next 24 hours or soonest available appointment; 11-20 minutes of medical discussion'
Where [CPTCode] = '98967';

UPDATE [CptCodes] 
Set [Description] = 'Telephone assessment and management service provided by a qualified nonphysician health care professional to an established patient, parent, or guardian not originating from a related assessment and management service provided within the previous 7 days nor leading to an assessment and management service or procedure within the next 24 hours or soonest available appointment; 21-30 minutes of medical discussion'
Where [CPTCode] = '98968';

UPDATE [CptCodes] 
Set [Description] = 'Moderate sedation services provided by the same physician or other qualified health care professional performing the diagnostic or therapeutic service that the sedation supports, requiring the presence of an independent trained observer to assist in the monitoring of the patient''s level of consciousness and physiological status; initial 15 minutes of intraservice time, patient age 5 years or older'
Where [CPTCode] = '99152';

UPDATE [CptCodes] 
Set [Description] = 'Moderate sedation services provided by the same physician or other qualified health care professional performing the diagnostic or therapeutic service that the sedation supports, requiring the presence of an independent trained observer to assist in the monitoring of the patient''s level of consciousness and physiological status; each additional 15 minutes intraservice time (List separately in addition to code for primary service)'
Where [CPTCode] = '99153';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of a new patient, which requires a medically appropriate history and/or examination and straightforward medical decision making. When using time for code selection, 15-29 minutes of total time is spent on the date of the encounter'
Where [CPTCode] = '99202';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of a new patient, which requires a medically appropriate history and/or examination and low level of medical decision making. When using time for code selection, 30-44 minutes of total time is spent on the date of the encounter'
Where [CPTCode] = '99203';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of a new patient, which requires a medically appropriate history and/or examination and moderate level of medical decision making. When using time for code selection, 45-59 minutes of total time is spent on the date of the encounter.'
Where [CPTCode] = '99204';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of a new patient, which requires a medically appropriate history and/or examination and high level of medical decision making. When using time for code selection, 60-74 minutes of total time is spent on the date of the encounter.'
Where [CPTCode] = '99205';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of an established patient, which requires a medically appropriate history and/or examination and straightforward medical decision making. When using time for code selection, 10-19 minutes of total time is spent on the date of the encounter.'
Where [CPTCode] = '99212';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of an established patient, which requires a medically appropriate history and/or examination and low level of medical decision making. When using time for code selection, 20-29 minutes of total time is spent on the date of the encounter'
Where [CPTCode] = '99213';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of an established patient, which requires a medically appropriate history and/or examination and moderate level of medical decision making. When using time for code selection, 30-39 minutes of total time is spent on the date of the encounter'
Where [CPTCode] = '99214';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient visit for the evaluation and management of an established patient, which requires a medically appropriate history and/or examination and high level of medical decision making. When using time for code selection, 40-54 minutes of total time is spent on the date of the encounter'
Where [CPTCode] = '99215';

UPDATE [CptCodes] 
Set [Description] = 'Initial hospital inpatient or observation care, per day, for the evaluation and management of a patient, which requires a medically appropriate history and/or examination and straightforward or low level medical decision making. When using total time on the date of the encounter for code selection, 40 minutes must be met or exceeded'
Where [CPTCode] = '99221';

UPDATE [CptCodes] 
Set [Description] = 'Initial hospital inpatient or observation care, per day, for the evaluation and management of a patient, which requires a medically appropriate history and/or examination and moderate level of medical decision making. When using total time on the date of the encounter for code selection, 55 minutes must be met or exceeded.'
Where [CPTCode] = '99222';

UPDATE [CptCodes] 
Set [Description] = 'Initial hospital inpatient or observation care, per day, for the evaluation and management of a patient, which requires a medically appropriate history and/or examination and high level of medical decision making. When using total time on the date of the encounter for code selection, 75 minutes must be met or exceeded'
Where [CPTCode] = '99223';

UPDATE [CptCodes] 
Set [Description] = 'Subsequent hospital inpatient or observation care, per day, for the evaluation and management of a patient, which requires a medically appropriate history and/or examination and straightforward or low level of medical decision making. When using total time on the date of the encounter for code selection, 25 minutes must be met or exceeded.'
Where [CPTCode] = '99231';

UPDATE [CptCodes] 
Set [Description] = 'Subsequent hospital inpatient or observation care, per day, for the evaluation and management of a patient, which requires a medically appropriate history and/or examination and moderate level of medical decision making. When using total time on the date of the encounter for code selection, 35 minutes must be met or exceeded'
Where [CPTCode] = '99232';

UPDATE [CptCodes] 
Set [Description] = 'Subsequent hospital inpatient or observation care, per day, for the evaluation and management of a patient, which requires a medically appropriate history and/or examination and high level of medical decision making. When using total time on the date of the encounter for code selection, 50 minutes must be met or exceeded'
    ,[FriendlyFull] ='Subsequent hospital inpatient or observation care, per day, for the evaluation and management of a patient, which requires a medically appropriate history and/or examination and high level of medical decision making. When using total time on the date of the encounter for code selection, 50 minutes must be met or exceeded'
Where [CPTCode] = '99233';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient consultation for a new or established patient, which requires a medically appropriate history and/or examination and moderate level of medical decision making. When using total time on the date of the encounter for code selection, 40 minutes must be met or exceeded'
Where [CPTCode] = '99244';

UPDATE [CptCodes] 
Set [Description] = 'Office or other outpatient consultation for a new or established patient, which requires a medically appropriate history and/or examination and high level of medical decision making. When using total time on the date of the encounter for code selection, 55 minutes must be met or exceeded'
Where [CPTCode] = '99245';

UPDATE [CptCodes] 
Set [Description] = 'Prolonged outpatient evaluation and management service(s) time with or without direct patient contact beyond the required time of the primary service when the primary service level has been selected using total time, each 15 minutes of total time (List separately in addition to the code of the outpatient Evaluation and Management service)'
Where [CPTCode] = '99417';

UPDATE [CptCodes] 
Set [Description] = 'Telephone evaluation and management service by a physician or other qualified health care professional who may report evaluation and management services provided to an established patient, parent, or guardian not originating from a related E/M service provided within the previous 7 days nor leading to an E/M service or procedure within the next 24 hours or soonest available appointment; 5-10 minutes of medical discussion'
Where [CPTCode] = '99441';

UPDATE [CptCodes] 
Set [Description] = 'Telephone evaluation and management service by a physician or other qualified health care professional who may report evaluation and management services provided to an established patient, parent, or guardian not originating from a related E/M service provided within the previous 7 days nor leading to an E/M service or procedure within the next 24 hours or soonest available appointment; 11-20 minutes of medical discussion'
Where [CPTCode] = '99442';

UPDATE [CptCodes] 
Set [Description] = 'Telephone services are non-face-to-face encounters originating from the established patient for evaluation or management of a problem provided by a qualified clinician. The problem may not be related to an E/M encounter that occurred within the previous seven days nor can the problem lead to an E/M encounter or other service within the following 24 hours or next available in-office appointment opening. Report 99441 for services lasting five to 10 minutes; 99442 for services lasting 11 to 20 minutes; and 99443 for calls lasting 21 to 30 minutes'
Where [CPTCode] = '99443';

UPDATE [CptCodes] 
Set [Description] = 'Image guided robotic linear accelerator-based stereotactic radiosurgery, delivery including collimator changes and custom plugging, fractionated treatment, all lesions, per session, second through fifth sessions, maximum five sessions per course of treatment'
Where [CPTCode] = 'G0340';

UPDATE [CptCodes] 
Set [Description] = 'Chemotherapy administration, intravenous infusion technique; initiation of infusion in the office/clinic setting using office/clinic pump/supplies, with continuation of the infusion in the community setting (e.g., home, domiciliary, rest home or assisted living) using a portable pump provided by the office/clinic, includes follow up office/clinic visit at the conclusion of the infusion'
Where [CPTCode] = 'G0498';

UPDATE [CptCodes] 
Set [Description] = 'Injection, tixagevimab and cilgavimab, for the pre-exposure prophylaxis only, for certain adults and pediatric individuals (12 years of age and older weighing at least 40kg) with no known SARS-CoV-2 exposure, who either have moderate to severely compromised immune systems or for whom vaccination with any available COVID-19 vaccine is not recommended due to a history of severe adverse reaction to a COVID-19 vaccine(s) and/or COVID-19 vaccine component(s), 300 mg'
Where [CPTCode] = 'Q0220';

UPDATE [CptCodes] 
Set [FriendlyFull] = 'Routine blood test where a sample is examined under a microscope. The basic components are counted: white blood cells (WBCs), red blood cells and platelets. The five WBC types also may be counted: neutrophils, lymphocytes, monocytes, eosinophils, basophils'
Where [CPTCode] = '85008';
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
