namespace MedExchange.BAL.Domains.OrderResultFiles.Helpers.Pdf.Concretes
{
    internal class PdfService : Contracts.IPdfService
    {
        private PdfFont boldFont;
        private PdfFont regularFont;
        private const float FONT_SIZE = 9f;
        private const float HEADING_SIZE = 11f;
        private const float TITLE_SIZE = 20f;
        public PdfService() { }
        public IFormFile GenereateRemitsPdf(RemittanceAdvicePdfDocumentDto content)
        {
            using var memoryStream = new MemoryStream();
            var writer = new PdfWriter(memoryStream);
            var pdfDocument = new PdfDocument(writer);

            pdfDocument.SetDefaultPageSize(PageSize.A4);

            var document = new Document(pdfDocument);
            document.SetMargins(20, 40, 20, 40);

            pdfDocument.AddEventHandler(PdfDocumentEvent.START_PAGE, new PDFHeaderEventHandler());

            DeviceRgb primaryColor = new(67, 77, 196);

            boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            var page = pdfDocument.AddNewPage();

            var title = new Paragraph(ResponseMessages.RemittanceAdviceDocument)
                .SetFontSize(TITLE_SIZE)
                .SetFontColor(primaryColor)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetBold().SetMarginTop(8).SetMarginBottom(40);

            document.Add(title);

            var gridTable1 = new Table(UnitValue.CreatePercentArray(new float[] { 33.33f, 33.33f, 33.34f }))
                .UseAllAvailableWidth()
                .SetBorder(Border.NO_BORDER);

            var remitanceFromCol = new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.TOP);

            remitanceFromCol.Add(CreateHeader("Remittance From"));
            remitanceFromCol.Add(CreateText("Accelerated Healthcare Solutions, LLC").SetTextAlignment(TextAlignment.CENTER));
            remitanceFromCol.Add(CreateText("MedExchange Services").SetTextAlignment(TextAlignment.CENTER));
            remitanceFromCol.Add(CreateText("P.O. Box 55294 Little Rock, AR 72215").SetTextAlignment(TextAlignment.CENTER));
            remitanceFromCol.Add(CreateText("Phone: 501-255-9316").SetTextAlignment(TextAlignment.CENTER));

            gridTable1.AddCell(remitanceFromCol);


            var remittanceReferenceCol = new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.TOP);

            remittanceReferenceCol.Add(CreateHeader("Remittance Reference"));
            remittanceReferenceCol.Add(CreateText("Remittance Advice Number: " + content.RemittanceReference.RemittanceAdviceNumber).SetTextAlignment(TextAlignment.CENTER));
            remittanceReferenceCol.Add(CreateText("Generated On: " + content.RemittanceReference.RemittanceAdviceGeneratedOn.ToString("MM/dd/yyyy")).SetTextAlignment(TextAlignment.CENTER));

            gridTable1.AddCell(remittanceReferenceCol);

            var documentReferenceCol = new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.TOP);

            documentReferenceCol.Add(CreateHeader("Document Reference"));
            var qrCode = new BarcodeQRCode($"AHS^MedExchange^Remit^{content.Id}");
            var pdfFormXObject = qrCode.CreateFormXObject(ColorConstants.BLACK, pdfDocument);
            var qrCodeImage = new Image(pdfFormXObject).SetWidth(80).SetHeight(80).SetHorizontalAlignment(HorizontalAlignment.CENTER);
            documentReferenceCol.Add(qrCodeImage);

            gridTable1.AddCell(documentReferenceCol);

            document.Add(gridTable1);

            var gridTable2 = new Table(UnitValue.CreatePercentArray(new float[] { 33.33f, 33.33f, 33.34f }))
                .UseAllAvailableWidth()
                .SetBorder(Border.NO_BORDER);

            var remittanceToCol = new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.TOP).SetMarginTop(4);

            remittanceToCol.Add(CreateHeader("Remittance To"));
            remittanceToCol.Add(CreateText(content.RemittanceTo.Name).SetTextAlignment(TextAlignment.CENTER));
            remittanceToCol.Add(CreateText(content.RemittanceTo.Attn).SetTextAlignment(TextAlignment.CENTER));
            remittanceToCol.Add(CreateText(content.RemittanceTo.Address).SetTextAlignment(TextAlignment.CENTER));

            gridTable2.AddCell(remittanceToCol);

            var remitanceToIdCol = new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.TOP).SetMarginTop(4);

            remitanceToIdCol.Add(CreateHeader("Remittance To Identifiers"));
            remitanceToIdCol.Add(CreateText("EIN #: " + content.RemittanceToIdentifiers.EIN).SetTextAlignment(TextAlignment.CENTER));
            remitanceToIdCol.Add(CreateText("NPI #: " + content.RemittanceToIdentifiers.NPI).SetTextAlignment(TextAlignment.CENTER));

            gridTable2.AddCell(remitanceToIdCol);

            var paymentReferenceCol = new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.TOP).SetMarginTop(4);

            paymentReferenceCol.Add(CreateHeader("Payment Reference"));
            paymentReferenceCol.Add(CreateText("Payment Date: " + content.PaymentReference.PaymentDate.ToString("MM/dd/yyyy")).SetTextAlignment(TextAlignment.CENTER));
            paymentReferenceCol.Add(CreateText("Payment Method: " + content.PaymentReference.PaymentMethod).SetTextAlignment(TextAlignment.CENTER));
            paymentReferenceCol.Add(CreateText("Payment Reference #: " + content.PaymentReference.PaymentReferenceNumber).SetTextAlignment(TextAlignment.CENTER));

            gridTable2.AddCell(paymentReferenceCol);

            document.Add(gridTable2);

            var paymentDetailsTitle = new Paragraph("Payment Details")
                .SetFontSize(TITLE_SIZE)
                .SetFontColor(primaryColor)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetBold().SetMarginTop(8).SetMarginBottom(4);

            document.Add(paymentDetailsTitle);

            var paymentDetailsSubtitle = new Paragraph("Non-Negotiable Payment")
                .SetFontSize(TITLE_SIZE)
                .SetFontColor(primaryColor)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(8);

            document.Add(paymentDetailsSubtitle);

            document.Add(CreateHeader("Remittance Details"));

            var remitanceDetailsTable = new Table(UnitValue.CreatePercentArray(new float[] { 25f, 25f, 25f, 25f }))
                .UseAllAvailableWidth();

            var remitanceDetailsTableRow1Col1 = new Cell().Add(CreateText("MRN").SetBold());
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow1Col1);
            var remitanceDetailsTableRow1Col2 = new Cell().Add(CreateText("Account Number").SetBold());
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow1Col2);
            var remitanceDetailsTableRow1Col3 = new Cell().Add(CreateText("Patient Name").SetBold());
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow1Col3);
            var remitanceDetailsTableRow1Col4 = new Cell().Add(CreateText("Internal Control Number (ICN)").SetBold());
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow1Col4);

            var remitanceDetailsTableRow2Col1 = new Cell().Add(CreateText(content.RemittanceDetails.MRN));
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow2Col1);
            var remitanceDetailsTableRow2Col2 = new Cell().Add(CreateText(content.RemittanceDetails.AccountNumber));
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow2Col2);
            var remitanceDetailsTableRow2Col3 = new Cell().Add(CreateText(content.RemittanceDetails.PatientName));
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow2Col3);
            var remitanceDetailsTableRow2Col4 = new Cell().Add(CreateText(content.RemittanceDetails.InternalControlNumber.ToString()));
            remitanceDetailsTable.AddCell(remitanceDetailsTableRow2Col4);

            document.Add(remitanceDetailsTable);

            var paymentDetailsTable = new Table(UnitValue.CreatePercentArray(new float[] { 16.7f, 16.7f, 16.6f, 16.6f, 16.7f, 16.7f }))
                .UseAllAvailableWidth();

            var paymentDetailsTableRow1Col1 = new Cell().Add(CreateText("Total Charged").SetBold());
            paymentDetailsTable.AddCell(paymentDetailsTableRow1Col1);
            var paymentDetailsTableRow1Col2 = new Cell().Add(CreateText("Total Allowed").SetBold());
            paymentDetailsTable.AddCell(paymentDetailsTableRow1Col2);
            var paymentDetailsTableRow1Col3 = new Cell().Add(CreateText("Total Adjusted").SetBold());
            paymentDetailsTable.AddCell(paymentDetailsTableRow1Col3);
            var paymentDetailsTableRow1Col4 = new Cell().Add(CreateText("Total Patient Responsibility").SetBold());
            paymentDetailsTable.AddCell(paymentDetailsTableRow1Col4);
            var paymentDetailsTableRow1Col5 = new Cell().Add(CreateText("Total Transferred").SetBold());
            paymentDetailsTable.AddCell(paymentDetailsTableRow1Col5);
            var paymentDetailsTableRow1Col6 = new Cell().Add(CreateText("Total Payment").SetBold());
            paymentDetailsTable.AddCell(paymentDetailsTableRow1Col6);

            var paymentDetailsTableRow2Col1 = new Cell().Add(CreateText(content.RemittanceDetails.TotalCharged.ToString()));
            paymentDetailsTable.AddCell(paymentDetailsTableRow2Col1);
            var paymentDetailsTableRow2Col2 = new Cell().Add(CreateText(content.RemittanceDetails.TotalAllowed.ToString()));
            paymentDetailsTable.AddCell(paymentDetailsTableRow2Col2);
            var paymentDetailsTableRow2Col3 = new Cell().Add(CreateText(content.RemittanceDetails.TotalAdjustment.ToString()));
            paymentDetailsTable.AddCell(paymentDetailsTableRow2Col3);
            var paymentDetailsTableRow2Col4 = new Cell().Add(CreateText(content.RemittanceDetails.TotalPatientResponsibility.ToString()));
            paymentDetailsTable.AddCell(paymentDetailsTableRow2Col4);
            var paymentDetailsTableRow2Col5 = new Cell().Add(CreateText(content.RemittanceDetails.TotalTransferred.ToString()));
            paymentDetailsTable.AddCell(paymentDetailsTableRow2Col5);
            var paymentDetailsTableRow2Col6 = new Cell().Add(CreateText(content.RemittanceDetails.TotalPayment.ToString()));
            paymentDetailsTable.AddCell(paymentDetailsTableRow2Col6);

            document.Add(paymentDetailsTable);

            document.Add(CreateHeader("Details"));

            var billableItemsDetailTable = new Table(UnitValue.CreatePercentArray(new float[] { 8.3f, 8.3f, 8.3f, 8.3f, 8.3f, 8.3f, 8.3f, 8.3f, 8.3f, 8.3f, 8.3f, 8.3f })).UseAllAvailableWidth();

            var billableItemsDetailTableRow1Col1 = new Cell().Add(CreateText("PROC").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col1);
            var billableItemsDetailTableRow1Col2 = new Cell().Add(CreateText("MOD").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col2);
            var billableItemsDetailTableRow1Col3 = new Cell().Add(CreateText("NOS").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col3);
            var billableItemsDetailTableRow1Col4 = new Cell().Add(CreateText("Billed").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col4);
            var billableItemsDetailTableRow1Col5 = new Cell().Add(CreateText("Allowed").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col5);
            var billableItemsDetailTableRow1Col6 = new Cell().Add(CreateText("Patient Rsponsibility").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col6);
            var billableItemsDetailTableRow1Col7 = new Cell().Add(CreateText("Code").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col7);
            var billableItemsDetailTableRow1Col8 = new Cell().Add(CreateText("Adjusted").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col8);
            var billableItemsDetailTableRow1Col9 = new Cell().Add(CreateText("Code").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col9);
            var billableItemsDetailTableRow1Col10 = new Cell().Add(CreateText("Transfered").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col10);
            var billableItemsDetailTableRow1Col11 = new Cell().Add(CreateText("Code").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col11);
            var billableItemsDetailTableRow1Col12 = new Cell().Add(CreateText("Paid").SetBold());
            billableItemsDetailTable.AddCell(billableItemsDetailTableRow1Col12);

            foreach (var billableItem in content.BillableItemDetails)
            {
                var mods = Formatter.SpaceSeparetedListToString(billableItem.MOD1, billableItem.MOD2, billableItem.MOD3, billableItem.MOD4);

                var billableItemsDetailTableCol1 = new Cell().Add(CreateText(billableItem.PROC));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol1);
                var billableItemsDetailTableCol2 = new Cell().Add(CreateText(mods));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol2);
                var billableItemsDetailTableCol3 = new Cell().Add(CreateText(billableItem.NOS.ToString()));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol3);
                var billableItemsDetailTableCol4 = new Cell().Add(CreateText(billableItem.Billed.ToString()));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol4);
                var billableItemsDetailTableCol5 = new Cell().Add(CreateText(billableItem.Allowed.ToString()));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol5);
                var billableItemsDetailTableCol6 = new Cell().Add(CreateText(billableItem.PatientResponsibility.ToString()));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol6);
                var billableItemsDetailTableCol7 = new Cell().Add(CreateText(billableItem.CodeAdjusted));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol7);
                var billableItemsDetailTableCol8 = new Cell().Add(CreateText(billableItem.Adjusted.ToString()));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol8);
                var billableItemsDetailTableCol9 = new Cell().Add(CreateText(billableItem.CodeTransferred));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol9);
                var billableItemsDetailTableCol10 = new Cell().Add(CreateText(billableItem.Transfered.ToString()));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol10);
                var billableItemsDetailTableCol11 = new Cell().Add(CreateText(billableItem.CodePaid));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol11);
                var billableItemsDetailTableCol12 = new Cell().Add(CreateText(billableItem.Paid.ToString()));
                billableItemsDetailTable.AddCell(billableItemsDetailTableCol12);
            }

            document.Add(billableItemsDetailTable);

            document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

            var summaryTitle = new Paragraph("Summary")
            .SetFontSize(TITLE_SIZE)
            .SetFontColor(primaryColor)
            .SetTextAlignment(TextAlignment.CENTER)
            .SetBold().SetMarginTop(8).SetMarginBottom(4);

            document.Add(summaryTitle);

            document.Add(CreateHeader("Summary"));

            var summaryTable = new Table(UnitValue.CreatePercentArray(new float[] { 14.29f, 14.28f, 14.29f, 14.28f, 14.29f, 14.28f, 14.29f }))
                .UseAllAvailableWidth();

            var summaryTableRow1Col1 = new Cell().Add(CreateText("# of Claims").SetBold());
            summaryTable.AddCell(summaryTableRow1Col1);
            var summaryTableRow1Col2 = new Cell().Add(CreateText("Billed Amount").SetBold());
            summaryTable.AddCell(summaryTableRow1Col2);
            var summaryTableRow1Col3 = new Cell().Add(CreateText("Allowed Amount").SetBold());
            summaryTable.AddCell(summaryTableRow1Col3);
            var summaryTableRow1Col4 = new Cell().Add(CreateText("Adjusted Amount").SetBold());
            summaryTable.AddCell(summaryTableRow1Col4);
            var summaryTableRow1Col5 = new Cell().Add(CreateText("Patient Responsibility Amount").SetBold());
            summaryTable.AddCell(summaryTableRow1Col5);
            var summaryTableRow1Col6 = new Cell().Add(CreateText("Transferred Amount").SetBold());
            summaryTable.AddCell(summaryTableRow1Col6);
            var summaryTableRow1Col7 = new Cell().Add(CreateText("Paid Amount").SetBold());
            summaryTable.AddCell(summaryTableRow1Col7);

            var summaryTableRow2Col1 = new Cell().Add(CreateText("1"));
            summaryTable.AddCell(summaryTableRow2Col1);
            var summaryTableRow2Col2 = new Cell().Add(CreateText(content.RemittanceDetails.TotalCharged.ToString()));
            summaryTable.AddCell(summaryTableRow2Col2);
            var summaryTableRow2Col3 = new Cell().Add(CreateText(content.RemittanceDetails.TotalAllowed.ToString()));
            summaryTable.AddCell(summaryTableRow2Col3);
            var summaryTableRow2Col4 = new Cell().Add(CreateText(content.RemittanceDetails.TotalAdjustment.ToString()));
            summaryTable.AddCell(summaryTableRow2Col4);
            var summaryTableRow2Col5 = new Cell().Add(CreateText(content.RemittanceDetails.TotalPatientResponsibility.ToString()));
            summaryTable.AddCell(summaryTableRow2Col5);
            var summaryTableRow2Col6 = new Cell().Add(CreateText(content.RemittanceDetails.TotalTransferred.ToString()));
            summaryTable.AddCell(summaryTableRow2Col6);
            var summaryTableRow2Col7 = new Cell().Add(CreateText(content.RemittanceDetails.TotalPayment.ToString()));
            summaryTable.AddCell(summaryTableRow2Col7);

            document.Add(summaryTable);

            var glossaryTitle = new Paragraph("Glossary")
            .SetFontSize(TITLE_SIZE)
            .SetFontColor(primaryColor)
            .SetTextAlignment(TextAlignment.CENTER)
            .SetBold().SetMarginTop(8).SetMarginBottom(4);

            document.Add(glossaryTitle);

            document.Add(CreateHeader("Patient Responsibility Codes"));

            var patientResponsibilityCodesGlossaryTable = new Table(UnitValue.CreatePercentArray(new float[] { 33.3f, 33.3f, 33.4f }))
                .UseAllAvailableWidth();

            var patientResponsibilityCodesGlossaryTableRow1Col1 = new Cell().Add(CreateText("Code").SetBold());
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow1Col1);
            var patientResponsibilityCodesGlossaryTableRow1Col2 = new Cell().Add(CreateText("Description").SetBold());
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow1Col2);
            var patientResponsibilityCodesGlossaryTableRow1Col3 = new Cell().Add(CreateText("Remark").SetBold());
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow1Col3);

            var patientResponsibilityCodesGlossaryTableRow2Col1 = new Cell().Add(CreateText("COPAY"));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow2Col1);
            var patientResponsibilityCodesGlossaryTableRow2Col2 = new Cell().Add(CreateText("Co-Payment"));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow2Col2);
            var patientResponsibilityCodesGlossaryTableRow2Col3 = new Cell().Add(CreateText(""));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow2Col3);
            var patientResponsibilityCodesGlossaryTableRow3Col1 = new Cell().Add(CreateText("COINS"));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow3Col1);
            var patientResponsibilityCodesGlossaryTableRow3Col2 = new Cell().Add(CreateText("Co-Insurance"));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow3Col2);
            var patientResponsibilityCodesGlossaryTableRow3Col3 = new Cell().Add(CreateText(""));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow3Col3);
            var patientResponsibilityCodesGlossaryTableRow4Col1 = new Cell().Add(CreateText("DED"));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow4Col1);
            var patientResponsibilityCodesGlossaryTableRow4Col2 = new Cell().Add(CreateText("Deductible"));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow4Col2);
            var patientResponsibilityCodesGlossaryTableRow4Col3 = new Cell().Add(CreateText(""));
            patientResponsibilityCodesGlossaryTable.AddCell(patientResponsibilityCodesGlossaryTableRow4Col3);

            document.Add(patientResponsibilityCodesGlossaryTable);

            document.Add(CreateHeader("Adjustment Codes"));

            var adjustmentCodesGlossaryTable = new Table(UnitValue.CreatePercentArray(new float[] { 33.3f, 33.3f, 33.4f }))
                .UseAllAvailableWidth();

            var adjustmentCodesGlossaryTableRow1Col1 = new Cell().Add(CreateText("Code").SetBold());
            adjustmentCodesGlossaryTable.AddCell(adjustmentCodesGlossaryTableRow1Col1);
            var adjustmentCodesGlossaryTableRow1Col2 = new Cell().Add(CreateText("Description").SetBold());
            adjustmentCodesGlossaryTable.AddCell(adjustmentCodesGlossaryTableRow1Col2);
            var adjustmentCodesGlossaryTableRow1Col3 = new Cell().Add(CreateText("Remark").SetBold());
            adjustmentCodesGlossaryTable.AddCell(adjustmentCodesGlossaryTableRow1Col3);

            var adjustmentCodesGlossaryTableRow2Col1 = new Cell().Add(CreateText("NA"));
            adjustmentCodesGlossaryTable.AddCell(adjustmentCodesGlossaryTableRow2Col1);
            var adjustmentCodesGlossaryTableRow2Col2 = new Cell().Add(CreateText("Not Applicable / No Adjustment"));
            adjustmentCodesGlossaryTable.AddCell(adjustmentCodesGlossaryTableRow2Col2);
            var adjustmentCodesGlossaryTableRow2Col3 = new Cell().Add(CreateText(""));
            adjustmentCodesGlossaryTable.AddCell(adjustmentCodesGlossaryTableRow2Col3);

            document.Add(adjustmentCodesGlossaryTable);

            document.Add(CreateHeader("Transfer Codes"));

            var transferCodesGlossaryTable = new Table(UnitValue.CreatePercentArray(new float[] { 33.3f, 33.3f, 33.4f }))
                .UseAllAvailableWidth();

            var transferCodesGlossaryTableRow1Col1 = new Cell().Add(CreateText("Code").SetBold());
            transferCodesGlossaryTable.AddCell(transferCodesGlossaryTableRow1Col1);
            var transferCodesGlossaryTableRow1Col2 = new Cell().Add(CreateText("Description").SetBold());
            transferCodesGlossaryTable.AddCell(transferCodesGlossaryTableRow1Col2);
            var transferCodesGlossaryTableRow1Col3 = new Cell().Add(CreateText("Remark").SetBold());
            transferCodesGlossaryTable.AddCell(transferCodesGlossaryTableRow1Col3);

            var transferCodesGlossaryTableRow2Col1 = new Cell().Add(CreateText("NA"));
            transferCodesGlossaryTable.AddCell(transferCodesGlossaryTableRow2Col1);
            var transferCodesGlossaryTableRow2Col2 = new Cell().Add(CreateText("Not Applicable / No Adjustment"));
            transferCodesGlossaryTable.AddCell(transferCodesGlossaryTableRow2Col2);
            var transferCodesGlossaryTableRow2Col3 = new Cell().Add(CreateText(""));
            transferCodesGlossaryTable.AddCell(transferCodesGlossaryTableRow2Col3);

            document.Add(transferCodesGlossaryTable);


            var disclaimerIntro = new Paragraph("By utilizing our services and accepting this payment, your practice acknowledges and agrees to the following terms as outlined in this disclaimer and in the MedExchange User Agreement:")
                .SetFont(regularFont)
                .SetFontSize(9)
                .SetMarginTop(10)
                .SetMarginBottom(10);

            document.Add(disclaimerIntro);

            var item1 = new Paragraph()
                .SetFontSize(9)
                .SetMarginLeft(20)
                .SetMarginBottom(10);
            item1.Add(new Text("1. ").SetFont(boldFont));
            item1.Add(new Text("The remittance advice issued serves as the final, non-negotiable determination of charges related to the services provided by your practice. By accepting this remittance, your practice acknowledges that payment has been issued in full to your expectations.")
                .SetFont(regularFont));
            document.Add(item1);

            var item2 = new Paragraph()
                .SetFontSize(9)
                .SetMarginLeft(20)
                .SetMarginBottom(10);
            item2.Add(new Text("2. ").SetFont(boldFont));
            item2.Add(new Text("The funds paid by the patient, and remitted to you by MedExchange, for the service encompass the entire cost of the service as quoted. Any additional items or services that are billed beyond the original quote, without the patient's prior written consent, must be adjusted off by your practice and will not be billed to the patient.")
                .SetFont(regularFont));
            document.Add(item2);

            var item3 = new Paragraph()
                .SetFontSize(9)
                .SetMarginLeft(20)
                .SetMarginBottom(5);
            item3.Add(new Text("3. ").SetFont(boldFont));
            item3.Add(new Text("The only exceptions to this are:")
                .SetFont(regularFont));
            document.Add(item3);

            var subItem1 = new Paragraph()
                .SetFontSize(9)
                .SetMarginLeft(40)
                .SetMarginBottom(10);
            subItem1.Add(new Text("� ").SetFont(regularFont));
            subItem1.Add(new Text("Items or services that the patient explicitly consented to and for which they made prior arrangements to pay your practice outside of the order placed in MedExchange. For such items, your practice made appropriate arrangements and is solely responsible for collecting any amounts due from the patient.")
                .SetFont(regularFont));
            document.Add(subItem1);

            var subItem2 = new Paragraph()
                .SetFontSize(9)
                .SetMarginLeft(40)
                .SetMarginBottom(10);
            subItem2.Add(new Text("� ").SetFont(regularFont));
            subItem2.Add(new Text("Items or services that were necessary due to exigent or emergent circumstances, which were provided to stabilize the patient or prevent a medically adverse event during the course of delivering the originally quoted services. These exigent or emergent needs must have been completely unexpected, unpredictable, and performed in the direct medical interests of the patient where it was not reasonably possible to obtain prior written consent from the patient. Such medically necessary emergent services fall outside of the scope of services ordered in MedExchange and your practice is solely responsible for collecting any amounts due from the patient.")
                .SetFont(regularFont));
            document.Add(subItem2);

            document.Close();

            var pdfBytes = memoryStream.ToArray();
            var fileName = $"{content.RemittanceDetails.InternalControlNumber} remittance advice.pdf";
            return pdfBytes.ToFormFile(fileName, "file");
        }
        private Paragraph CreateHeader(string text)
        {
            return new Paragraph(text)
                .SetFont(boldFont)
                .SetFontSize(HEADING_SIZE)
                .SetMarginBottom(3)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetBackgroundColor(ColorConstants.BLACK)
                .SetFontColor(ColorConstants.WHITE);
        }
        private Paragraph CreateText(string text)
        {
            return new Paragraph(text)
                .SetFont(regularFont)
                .SetFontSize(FONT_SIZE)
                .SetMarginTop(1)
                .SetMarginBottom(1);

        }
    }
}