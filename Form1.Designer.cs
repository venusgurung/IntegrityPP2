using System.Drawing;
using System.Windows.Forms;

namespace PP2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            Label policyTitle;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            toolbar = new Panel();
            recordIDLabel = new Label();
            txtRecordID = new TextBox();
            searchLabel = new Label();
            cmbSearchBy = new ComboBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnNew = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnCancel = new Button();
            btnLogin = new Button();
            btnRegister = new Button();
            btnLogout = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            page1 = new Panel();
            pictureBox1 = new PictureBox();
            txtInitialFacultyDateLabel = new Label();
            txtInitialFacultyNameLabel = new Label();
            txtInitialFacultySignatureLabel = new Label();
            txtViolationLabel = new Label();
            txtDepartmentLabel = new Label();
            txtAssignmentLabel = new Label();
            txtCourseNumberLabel = new Label();
            txtCourseNameLabel = new Label();
            txtCaseDateLabel = new Label();
            txtFacultyNameLabel = new Label();
            txtStudentEmailLabel = new Label();
            txtStudentIDLabel = new Label();
            txtStudentNameLabel = new Label();
            osaLabel = new Label();
            txtOSA = new TextBox();
            university = new Label();
            address = new Label();
            caseTitle = new Label();
            printNote = new Label();
            stepOne = new Label();
            facultyInstructions = new Label();
            txtStudentName = new TextBox();
            txtStudentID = new TextBox();
            txtStudentEmail = new TextBox();
            txtFacultyName = new TextBox();
            txtCaseDate = new TextBox();
            txtCourseName = new TextBox();
            txtCourseNumber = new TextBox();
            txtAssignment = new TextBox();
            txtDepartment = new TextBox();
            txtTermIDLabel = new Label();
            txtTermID = new TextBox();
            txtViolation = new TextBox();
            sanctionGuidance = new Label();
            txtInitialFacultySignature = new TextBox();
            txtInitialFacultyName = new TextBox();
            txtInitialFacultyDate = new TextBox();
            page1FormCode = new Label();
            page1Footer = new Label();
            tabPage2 = new TabPage();
            page2 = new Panel();
            studentInstructions = new Label();
            txtAcknowledgedStudentLabel = new Label();
            txtAcknowledgedStudent = new TextBox();
            acknowledgmentText = new Label();
            grpStudentReview = new Panel();
            grpStudentReviewQuestion = new Label();
            grpStudentReviewYes = new RadioButton();
            grpStudentReviewNo = new RadioButton();
            studentCommentsNote = new Label();
            txtMyTRUEmailLabel = new Label();
            txtMyTRUEmail = new TextBox();
            txtStudentSignatureLabel = new Label();
            txtStudentSignature = new TextBox();
            txtStudentDateLabel = new Label();
            txtStudentDate = new TextBox();
            emailNote = new Label();
            stepThree = new Label();
            facultyFollowup = new Label();
            txtFollowupFacultySignatureLabel = new Label();
            txtFollowupFacultySignature = new TextBox();
            txtFollowupFacultyNameLabel = new Label();
            txtFollowupFacultyName = new TextBox();
            txtFollowupFacultyDateLabel = new Label();
            txtFollowupFacultyDate = new TextBox();
            page2FormCode = new Label();
            page2Footer = new Label();
            tabPage3 = new TabPage();
            page3 = new Panel();
            stepFour = new Label();
            chairInstructions = new Label();
            grpChairAgreement = new Panel();
            grpChairAgreementQuestion = new Label();
            grpChairAgreementYes = new RadioButton();
            grpChairAgreementNo = new RadioButton();
            txtChairExplanationLabel = new Label();
            txtChairExplanation = new TextBox();
            txtChairCommentsLabel = new Label();
            txtChairComments = new TextBox();
            txtChairSignatureLabel = new Label();
            txtChairSignature = new TextBox();
            txtChairNameLabel = new Label();
            txtChairName = new TextBox();
            txtChairDateLabel = new Label();
            txtChairDate = new TextBox();
            stepFive = new Label();
            deanInstructions = new Label();
            grpDeanAgreement = new Panel();
            grpDeanAgreementQuestion = new Label();
            grpDeanAgreementYes = new RadioButton();
            grpDeanAgreementNo = new RadioButton();
            txtDeanExplanationLabel = new Label();
            txtDeanExplanation = new TextBox();
            txtDeanCommentsLabel = new Label();
            txtDeanComments = new TextBox();
            page3FormCode = new Label();
            page3Footer = new Label();
            tabPage4 = new TabPage();
            page4 = new Panel();
            commentsTitle4 = new Label();
            txtFacultyComments = new TextBox();
            page4FormCode = new Label();
            page4Footer = new Label();
            tabPage5 = new TabPage();
            page5 = new Panel();
            commentsTitle5 = new Label();
            txtStudentComments = new TextBox();
            page5FormCode = new Label();
            page5Footer = new Label();
            stepTwo = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            policyTitle = new Label();
            toolbar.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            page1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPage2.SuspendLayout();
            page2.SuspendLayout();
            grpStudentReview.SuspendLayout();
            tabPage3.SuspendLayout();
            page3.SuspendLayout();
            grpChairAgreement.SuspendLayout();
            grpDeanAgreement.SuspendLayout();
            tabPage4.SuspendLayout();
            page4.SuspendLayout();
            tabPage5.SuspendLayout();
            page5.SuspendLayout();
            SuspendLayout();
            // 
            // policyTitle
            // 
            policyTitle.Font = new Font("Segoe UI", 10F);
            policyTitle.ForeColor = Color.FromArgb(30, 35, 40);
            policyTitle.Location = new Point(15, 63);
            policyTitle.Name = "policyTitle";
            policyTitle.Size = new Size(400, 22);
            policyTitle.TabIndex = 4;
            policyTitle.Text = "ACADEMIC INTEGRITY POLICY ED 5-0";
            // 
            // toolbar
            // 
            toolbar.BackColor = Color.FromArgb(235, 240, 243);
            toolbar.Controls.Add(recordIDLabel);
            toolbar.Controls.Add(txtRecordID);
            toolbar.Controls.Add(searchLabel);
            toolbar.Controls.Add(cmbSearchBy);
            toolbar.Controls.Add(txtSearch);
            toolbar.Controls.Add(btnSearch);
            toolbar.Controls.Add(btnNew);
            toolbar.Controls.Add(btnUpdate);
            toolbar.Controls.Add(btnSave);
            toolbar.Controls.Add(btnDelete);
            toolbar.Controls.Add(btnCancel);
            toolbar.Controls.Add(btnLogin);
            toolbar.Controls.Add(btnRegister);
            toolbar.Controls.Add(btnLogout);
            toolbar.Dock = DockStyle.Top;
            toolbar.Location = new Point(0, 0);
            toolbar.Name = "toolbar";
            toolbar.Size = new Size(1080, 97);
            toolbar.TabIndex = 1;
            // 
            // recordIDLabel
            // 
            recordIDLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            recordIDLabel.ForeColor = Color.FromArgb(30, 35, 40);
            recordIDLabel.Location = new Point(18, 12);
            recordIDLabel.Name = "recordIDLabel";
            recordIDLabel.Size = new Size(75, 24);
            recordIDLabel.TabIndex = 0;
            recordIDLabel.Text = "Record ID";
            // 
            // txtRecordID
            // 
            txtRecordID.Location = new Point(92, 9);
            txtRecordID.Name = "txtRecordID";
            txtRecordID.ReadOnly = true;
            txtRecordID.Size = new Size(124, 23);
            txtRecordID.TabIndex = 1;
            // 
            // searchLabel
            // 
            searchLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchLabel.ForeColor = Color.FromArgb(30, 35, 40);
            searchLabel.Location = new Point(232, 12);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(66, 24);
            searchLabel.TabIndex = 2;
            searchLabel.Text = "Search by";
            // 
            // cmbSearchBy
            // 
            cmbSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchBy.Items.AddRange(new object[] { "Student ID", "Student Name", "Course Name", "Course Number", "Faculty Name", "Department Name", "Term ID" });
            cmbSearchBy.Location = new Point(304, 9);
            cmbSearchBy.Name = "cmbSearchBy";
            cmbSearchBy.Size = new Size(175, 23);
            cmbSearchBy.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(490, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(380, 23);
            txtSearch.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(882, 8);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 30);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            // 
            // btnNew
            // 
            btnNew.Location = new Point(18, 52);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(112, 34);
            btnNew.TabIndex = 6;
            btnNew.Text = "New case";
            btnNew.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(140, 52);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(262, 52);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(384, 52);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(506, 52);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(628, 52);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(112, 34);
            btnLogin.TabIndex = 11;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(750, 52);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(112, 34);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(872, 52);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 34);
            btnLogout.TabIndex = 13;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 10F);
            tabControl1.Location = new Point(0, 97);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1080, 753);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.AutoScroll = true;
            tabPage1.BackColor = Color.FromArgb(225, 229, 232);
            tabPage1.Controls.Add(page1);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(12);
            tabPage1.Size = new Size(1072, 723);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Page 1 - Faculty report";
            // 
            // page1
            // 
            page1.BackColor = Color.White;
            page1.BorderStyle = BorderStyle.FixedSingle;
            page1.Controls.Add(pictureBox1);
            page1.Controls.Add(txtInitialFacultyDateLabel);
            page1.Controls.Add(txtInitialFacultyNameLabel);
            page1.Controls.Add(txtInitialFacultySignatureLabel);
            page1.Controls.Add(txtViolationLabel);
            page1.Controls.Add(txtDepartmentLabel);
            page1.Controls.Add(txtAssignmentLabel);
            page1.Controls.Add(txtCourseNumberLabel);
            page1.Controls.Add(txtCourseNameLabel);
            page1.Controls.Add(txtCaseDateLabel);
            page1.Controls.Add(txtFacultyNameLabel);
            page1.Controls.Add(txtStudentEmailLabel);
            page1.Controls.Add(txtStudentIDLabel);
            page1.Controls.Add(txtStudentNameLabel);
            page1.Controls.Add(osaLabel);
            page1.Controls.Add(txtOSA);
            page1.Controls.Add(university);
            page1.Controls.Add(address);
            page1.Controls.Add(policyTitle);
            page1.Controls.Add(caseTitle);
            page1.Controls.Add(printNote);
            page1.Controls.Add(stepOne);
            page1.Controls.Add(facultyInstructions);
            page1.Controls.Add(txtStudentName);
            page1.Controls.Add(txtStudentID);
            page1.Controls.Add(txtStudentEmail);
            page1.Controls.Add(txtFacultyName);
            page1.Controls.Add(txtCaseDate);
            page1.Controls.Add(txtCourseName);
            page1.Controls.Add(txtCourseNumber);
            page1.Controls.Add(txtAssignment);
            page1.Controls.Add(txtDepartment);
            page1.Controls.Add(txtTermIDLabel);
            page1.Controls.Add(txtTermID);
            page1.Controls.Add(txtViolation);
            page1.Controls.Add(sanctionGuidance);
            page1.Controls.Add(txtInitialFacultySignature);
            page1.Controls.Add(txtInitialFacultyName);
            page1.Controls.Add(txtInitialFacultyDate);
            page1.Controls.Add(page1FormCode);
            page1.Controls.Add(page1Footer);
            page1.Location = new Point(12, 12);
            page1.Name = "page1";
            page1.Size = new Size(980, 1200);
            page1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.TRULOGO;
            pictureBox1.Location = new Point(600, 60);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(90, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 44;
            pictureBox1.TabStop = false;
            // 
            // txtInitialFacultyDateLabel
            // 
            txtInitialFacultyDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtInitialFacultyDateLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtInitialFacultyDateLabel.Location = new Point(679, 1060);
            txtInitialFacultyDateLabel.Name = "txtInitialFacultyDateLabel";
            txtInitialFacultyDateLabel.Size = new Size(135, 19);
            txtInitialFacultyDateLabel.TabIndex = 40;
            txtInitialFacultyDateLabel.Text = "Date (yyyy-mm-dd)";
            // 
            // txtInitialFacultyNameLabel
            // 
            txtInitialFacultyNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtInitialFacultyNameLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtInitialFacultyNameLabel.Location = new Point(394, 1060);
            txtInitialFacultyNameLabel.Name = "txtInitialFacultyNameLabel";
            txtInitialFacultyNameLabel.Size = new Size(158, 21);
            txtInitialFacultyNameLabel.TabIndex = 38;
            txtInitialFacultyNameLabel.Text = "Name of Faculty Member";
            // 
            // txtInitialFacultySignatureLabel
            // 
            txtInitialFacultySignatureLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtInitialFacultySignatureLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtInitialFacultySignatureLabel.Location = new Point(39, 1061);
            txtInitialFacultySignatureLabel.Name = "txtInitialFacultySignatureLabel";
            txtInitialFacultySignatureLabel.Size = new Size(179, 21);
            txtInitialFacultySignatureLabel.TabIndex = 36;
            txtInitialFacultySignatureLabel.Text = "Signature of Faculty Member";
            // 
            // txtViolationLabel
            // 
            txtViolationLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtViolationLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtViolationLabel.Location = new Point(40, 624);
            txtViolationLabel.Name = "txtViolationLabel";
            txtViolationLabel.Size = new Size(761, 31);
            txtViolationLabel.TabIndex = 29;
            txtViolationLabel.Text = "Description of Violation of Academic Integrity Policy ED 5-0 with respect to a particular assignment or exam \r\n(use Page 4 if more room is needed)";
            // 
            // txtDepartmentLabel
            // 
            txtDepartmentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtDepartmentLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtDepartmentLabel.Location = new Point(382, 549);
            txtDepartmentLabel.Name = "txtDepartmentLabel";
            txtDepartmentLabel.Size = new Size(80, 18);
            txtDepartmentLabel.TabIndex = 25;
            txtDepartmentLabel.Text = "Department";
            // 
            // txtAssignmentLabel
            // 
            txtAssignmentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtAssignmentLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtAssignmentLabel.Location = new Point(40, 549);
            txtAssignmentLabel.Name = "txtAssignmentLabel";
            txtAssignmentLabel.Size = new Size(213, 20);
            txtAssignmentLabel.TabIndex = 23;
            txtAssignmentLabel.Text = "Assignment Number or Exam";
            // 
            // txtCourseNumberLabel
            // 
            txtCourseNumberLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtCourseNumberLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtCourseNumberLabel.Location = new Point(825, 484);
            txtCourseNumberLabel.Name = "txtCourseNumberLabel";
            txtCourseNumberLabel.Size = new Size(96, 21);
            txtCourseNumberLabel.TabIndex = 21;
            txtCourseNumberLabel.Text = "Course Number";
            // 
            // txtCourseNameLabel
            // 
            txtCourseNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtCourseNameLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtCourseNameLabel.Location = new Point(629, 485);
            txtCourseNameLabel.Name = "txtCourseNameLabel";
            txtCourseNameLabel.Size = new Size(150, 21);
            txtCourseNameLabel.TabIndex = 19;
            txtCourseNameLabel.Text = "Course Name";
            // 
            // txtCaseDateLabel
            // 
            txtCaseDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtCaseDateLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtCaseDateLabel.Location = new Point(385, 485);
            txtCaseDateLabel.Name = "txtCaseDateLabel";
            txtCaseDateLabel.Size = new Size(115, 21);
            txtCaseDateLabel.TabIndex = 17;
            txtCaseDateLabel.Text = "Date (yyyy-mm-dd)";
            // 
            // txtFacultyNameLabel
            // 
            txtFacultyNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFacultyNameLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtFacultyNameLabel.Location = new Point(40, 484);
            txtFacultyNameLabel.Name = "txtFacultyNameLabel";
            txtFacultyNameLabel.Size = new Size(159, 21);
            txtFacultyNameLabel.TabIndex = 15;
            txtFacultyNameLabel.Text = "Faculty Member Name";
            // 
            // txtStudentEmailLabel
            // 
            txtStudentEmailLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtStudentEmailLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtStudentEmailLabel.Location = new Point(629, 422);
            txtStudentEmailLabel.Name = "txtStudentEmailLabel";
            txtStudentEmailLabel.Size = new Size(231, 21);
            txtStudentEmailLabel.TabIndex = 13;
            txtStudentEmailLabel.Text = "Student Email";
            // 
            // txtStudentIDLabel
            // 
            txtStudentIDLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtStudentIDLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtStudentIDLabel.Location = new Point(385, 422);
            txtStudentIDLabel.Name = "txtStudentIDLabel";
            txtStudentIDLabel.Size = new Size(103, 21);
            txtStudentIDLabel.TabIndex = 11;
            txtStudentIDLabel.Text = "Student Number";
            // 
            // txtStudentNameLabel
            // 
            txtStudentNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtStudentNameLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtStudentNameLabel.Location = new Point(45, 422);
            txtStudentNameLabel.Name = "txtStudentNameLabel";
            txtStudentNameLabel.Size = new Size(107, 21);
            txtStudentNameLabel.TabIndex = 9;
            txtStudentNameLabel.Text = "Student Name";
            // 
            // osaLabel
            // 
            osaLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            osaLabel.ForeColor = Color.FromArgb(30, 35, 40);
            osaLabel.Location = new Point(15, 12);
            osaLabel.Name = "osaLabel";
            osaLabel.Size = new Size(754, 23);
            osaLabel.TabIndex = 0;
            osaLabel.Text = "This space is for OSA use only.";
            // 
            // txtOSA
            // 
            txtOSA.Location = new Point(15, 12);
            txtOSA.Multiline = true;
            txtOSA.Name = "txtOSA";
            txtOSA.Size = new Size(937, 48);
            txtOSA.TabIndex = 1;
            // 
            // university
            // 
            university.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            university.ForeColor = Color.FromArgb(30, 35, 40);
            university.Location = new Point(696, 60);
            university.Name = "university";
            university.Size = new Size(105, 72);
            university.TabIndex = 2;
            university.Text = "THOMPSON\r\nRIVERS \r\nUNIVERSITY";
            university.Click += university_Click;
            // 
            // address
            // 
            address.Font = new Font("Segoe UI", 9F);
            address.ForeColor = Color.FromArgb(30, 35, 40);
            address.Location = new Point(807, 65);
            address.Name = "address";
            address.Size = new Size(145, 67);
            address.TabIndex = 3;
            address.Text = "805 TRU Way\r\nKamloops, BC, Canada\r\nV2C 0C8\r\ntru.ca/aic";
            // 
            // caseTitle
            // 
            caseTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            caseTitle.ForeColor = Color.FromArgb(30, 35, 40);
            caseTitle.Location = new Point(15, 85);
            caseTitle.Name = "caseTitle";
            caseTitle.Size = new Size(559, 28);
            caseTitle.TabIndex = 5;
            caseTitle.Text = "Case Report Form: On Campus Course";
            // 
            // printNote
            // 
            printNote.BackColor = Color.Black;
            printNote.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            printNote.ForeColor = Color.White;
            printNote.Location = new Point(15, 132);
            printNote.Name = "printNote";
            printNote.Size = new Size(937, 43);
            printNote.TabIndex = 6;
            printNote.Text = "This form can be completed using a printed copy, or using the latest version of \r\nAdobe Reader or Adobe Acrobat electronically.";
            // 
            // stepOne
            // 
            stepOne.BackColor = Color.White;
            stepOne.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            stepOne.ForeColor = Color.Black;
            stepOne.Location = new Point(15, 188);
            stepOne.Name = "stepOne";
            stepOne.Padding = new Padding(8, 0, 0, 0);
            stepOne.Size = new Size(937, 32);
            stepOne.TabIndex = 7;
            stepOne.Text = "Step One - To be completed by Faculty Member";
            stepOne.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // facultyInstructions
            // 
            facultyInstructions.BackColor = Color.Gainsboro;
            facultyInstructions.Font = new Font("Segoe UI", 10F);
            facultyInstructions.ForeColor = Color.FromArgb(30, 35, 40);
            facultyInstructions.Location = new Point(34, 220);
            facultyInstructions.Name = "facultyInstructions";
            facultyInstructions.Size = new Size(912, 144);
            facultyInstructions.TabIndex = 8;
            facultyInstructions.Text = resources.GetString("facultyInstructions.Text");
            // 
            // txtStudentName
            // 
            txtStudentName.BorderStyle = BorderStyle.FixedSingle;
            txtStudentName.Font = new Font("Segoe UI", 10F);
            txtStudentName.Location = new Point(34, 418);
            txtStudentName.Multiline = true;
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(345, 64);
            txtStudentName.TabIndex = 10;
            // 
            // txtStudentID
            // 
            txtStudentID.BorderStyle = BorderStyle.FixedSingle;
            txtStudentID.Font = new Font("Segoe UI", 10F);
            txtStudentID.Location = new Point(376, 418);
            txtStudentID.Multiline = true;
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(247, 64);
            txtStudentID.TabIndex = 12;
            // 
            // txtStudentEmail
            // 
            txtStudentEmail.BorderStyle = BorderStyle.FixedSingle;
            txtStudentEmail.Font = new Font("Segoe UI", 10F);
            txtStudentEmail.Location = new Point(623, 418);
            txtStudentEmail.Multiline = true;
            txtStudentEmail.Name = "txtStudentEmail";
            txtStudentEmail.Size = new Size(323, 64);
            txtStudentEmail.TabIndex = 14;
            // 
            // txtFacultyName
            // 
            txtFacultyName.BorderStyle = BorderStyle.FixedSingle;
            txtFacultyName.Font = new Font("Segoe UI", 10F);
            txtFacultyName.Location = new Point(34, 480);
            txtFacultyName.Multiline = true;
            txtFacultyName.Name = "txtFacultyName";
            txtFacultyName.Size = new Size(345, 66);
            txtFacultyName.TabIndex = 16;
            // 
            // txtCaseDate
            // 
            txtCaseDate.BorderStyle = BorderStyle.FixedSingle;
            txtCaseDate.Font = new Font("Segoe UI", 10F);
            txtCaseDate.Location = new Point(376, 480);
            txtCaseDate.Multiline = true;
            txtCaseDate.Name = "txtCaseDate";
            txtCaseDate.Size = new Size(247, 66);
            txtCaseDate.TabIndex = 18;
            // 
            // txtCourseName
            // 
            txtCourseName.BorderStyle = BorderStyle.FixedSingle;
            txtCourseName.Font = new Font("Segoe UI", 10F);
            txtCourseName.Location = new Point(623, 480);
            txtCourseName.Multiline = true;
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(196, 67);
            txtCourseName.TabIndex = 20;
            // 
            // txtCourseNumber
            // 
            txtCourseNumber.BorderStyle = BorderStyle.FixedSingle;
            txtCourseNumber.Font = new Font("Segoe UI", 10F);
            txtCourseNumber.Location = new Point(815, 480);
            txtCourseNumber.Multiline = true;
            txtCourseNumber.Name = "txtCourseNumber";
            txtCourseNumber.Size = new Size(131, 66);
            txtCourseNumber.TabIndex = 22;
            // 
            // txtAssignment
            // 
            txtAssignment.BorderStyle = BorderStyle.FixedSingle;
            txtAssignment.Font = new Font("Segoe UI", 10F);
            txtAssignment.Location = new Point(34, 546);
            txtAssignment.Multiline = true;
            txtAssignment.Name = "txtAssignment";
            txtAssignment.Size = new Size(345, 64);
            txtAssignment.TabIndex = 24;
            // 
            // txtDepartment
            // 
            txtDepartment.BorderStyle = BorderStyle.FixedSingle;
            txtDepartment.Font = new Font("Segoe UI", 10F);
            txtDepartment.Location = new Point(376, 546);
            txtDepartment.Multiline = true;
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(307, 64);
            txtDepartment.TabIndex = 26;
            // 
            // txtTermIDLabel
            // 
            txtTermIDLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtTermIDLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtTermIDLabel.Location = new Point(706, 550);
            txtTermIDLabel.Name = "txtTermIDLabel";
            txtTermIDLabel.Size = new Size(172, 21);
            txtTermIDLabel.TabIndex = 27;
            txtTermIDLabel.Text = "Term or Semester (Term ID)";
            // 
            // txtTermID
            // 
            txtTermID.BorderStyle = BorderStyle.FixedSingle;
            txtTermID.Font = new Font("Segoe UI", 10F);
            txtTermID.Location = new Point(679, 546);
            txtTermID.Multiline = true;
            txtTermID.Name = "txtTermID";
            txtTermID.Size = new Size(267, 64);
            txtTermID.TabIndex = 28;
            // 
            // txtViolation
            // 
            txtViolation.AcceptsReturn = true;
            txtViolation.BorderStyle = BorderStyle.FixedSingle;
            txtViolation.Font = new Font("Segoe UI", 10F);
            txtViolation.Location = new Point(34, 609);
            txtViolation.Multiline = true;
            txtViolation.Name = "txtViolation";
            txtViolation.ScrollBars = ScrollBars.Vertical;
            txtViolation.Size = new Size(912, 156);
            txtViolation.TabIndex = 30;
            // 
            // sanctionGuidance
            // 
            sanctionGuidance.Font = new Font("Segoe UI", 10F);
            sanctionGuidance.ForeColor = Color.FromArgb(30, 35, 40);
            sanctionGuidance.Location = new Point(34, 779);
            sanctionGuidance.Name = "sanctionGuidance";
            sanctionGuidance.Size = new Size(912, 272);
            sanctionGuidance.TabIndex = 31;
            sanctionGuidance.Text = resources.GetString("sanctionGuidance.Text");
            // 
            // txtInitialFacultySignature
            // 
            txtInitialFacultySignature.BorderStyle = BorderStyle.FixedSingle;
            txtInitialFacultySignature.Font = new Font("Segoe UI", 10F);
            txtInitialFacultySignature.Location = new Point(34, 1054);
            txtInitialFacultySignature.Multiline = true;
            txtInitialFacultySignature.Name = "txtInitialFacultySignature";
            txtInitialFacultySignature.Size = new Size(353, 51);
            txtInitialFacultySignature.TabIndex = 37;
            // 
            // txtInitialFacultyName
            // 
            txtInitialFacultyName.BorderStyle = BorderStyle.FixedSingle;
            txtInitialFacultyName.Font = new Font("Segoe UI", 10F);
            txtInitialFacultyName.Location = new Point(386, 1054);
            txtInitialFacultyName.Multiline = true;
            txtInitialFacultyName.Name = "txtInitialFacultyName";
            txtInitialFacultyName.Size = new Size(280, 51);
            txtInitialFacultyName.TabIndex = 39;
            // 
            // txtInitialFacultyDate
            // 
            txtInitialFacultyDate.BorderStyle = BorderStyle.FixedSingle;
            txtInitialFacultyDate.Font = new Font("Segoe UI", 10F);
            txtInitialFacultyDate.Location = new Point(666, 1054);
            txtInitialFacultyDate.Multiline = true;
            txtInitialFacultyDate.Name = "txtInitialFacultyDate";
            txtInitialFacultyDate.Size = new Size(280, 51);
            txtInitialFacultyDate.TabIndex = 41;
            // 
            // page1FormCode
            // 
            page1FormCode.Font = new Font("Segoe UI", 9F);
            page1FormCode.ForeColor = Color.FromArgb(30, 35, 40);
            page1FormCode.Location = new Point(28, 1135);
            page1FormCode.Name = "page1FormCode";
            page1FormCode.Size = new Size(924, 20);
            page1FormCode.TabIndex = 42;
            page1FormCode.Text = "FSD21001";
            page1FormCode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // page1Footer
            // 
            page1Footer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            page1Footer.ForeColor = Color.FromArgb(30, 35, 40);
            page1Footer.Location = new Point(28, 1155);
            page1Footer.Name = "page1Footer";
            page1Footer.Size = new Size(924, 25);
            page1Footer.TabIndex = 43;
            page1Footer.Text = "PAGE 1 of 5";
            page1Footer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage2
            // 
            tabPage2.AutoScroll = true;
            tabPage2.BackColor = Color.FromArgb(225, 229, 232);
            tabPage2.Controls.Add(page2);
            tabPage2.Location = new Point(4, 26);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(12);
            tabPage2.Size = new Size(1072, 723);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Page 2 - Student response";
            // 
            // page2
            // 
            page2.BackColor = Color.White;
            page2.BorderStyle = BorderStyle.FixedSingle;
            page2.Controls.Add(txtFollowupFacultyDateLabel);
            page2.Controls.Add(txtFollowupFacultyNameLabel);
            page2.Controls.Add(txtFollowupFacultySignatureLabel);
            page2.Controls.Add(txtStudentSignatureLabel);
            page2.Controls.Add(txtStudentDateLabel);
            page2.Controls.Add(stepTwo);
            page2.Controls.Add(studentInstructions);
            page2.Controls.Add(txtAcknowledgedStudentLabel);
            page2.Controls.Add(txtAcknowledgedStudent);
            page2.Controls.Add(acknowledgmentText);
            page2.Controls.Add(grpStudentReview);
            page2.Controls.Add(studentCommentsNote);
            page2.Controls.Add(txtMyTRUEmailLabel);
            page2.Controls.Add(txtMyTRUEmail);
            page2.Controls.Add(label1);
            page2.Controls.Add(txtStudentSignature);
            page2.Controls.Add(txtStudentDate);
            page2.Controls.Add(emailNote);
            page2.Controls.Add(stepThree);
            page2.Controls.Add(facultyFollowup);
            page2.Controls.Add(txtFollowupFacultySignature);
            page2.Controls.Add(txtFollowupFacultyName);
            page2.Controls.Add(txtFollowupFacultyDate);
            page2.Controls.Add(page2FormCode);
            page2.Controls.Add(page2Footer);
            page2.Controls.Add(textBox1);
            page2.Location = new Point(12, 12);
            page2.Name = "page2";
            page2.Size = new Size(980, 1100);
            page2.TabIndex = 0;
            // 
            // studentInstructions
            // 
            studentInstructions.BackColor = Color.Silver;
            studentInstructions.Font = new Font("Segoe UI", 10F);
            studentInstructions.ForeColor = Color.FromArgb(30, 35, 40);
            studentInstructions.Location = new Point(34, 70);
            studentInstructions.Name = "studentInstructions";
            studentInstructions.Size = new Size(912, 155);
            studentInstructions.TabIndex = 1;
            studentInstructions.Text = resources.GetString("studentInstructions.Text");
            // 
            // txtAcknowledgedStudentLabel
            // 
            txtAcknowledgedStudentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtAcknowledgedStudentLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtAcknowledgedStudentLabel.Location = new Point(34, 233);
            txtAcknowledgedStudentLabel.Name = "txtAcknowledgedStudentLabel";
            txtAcknowledgedStudentLabel.Size = new Size(912, 21);
            txtAcknowledgedStudentLabel.TabIndex = 2;
            txtAcknowledgedStudentLabel.Text = "I, (STUDENT NAME, TYPED or PRINTED)";
            // 
            // txtAcknowledgedStudent
            // 
            txtAcknowledgedStudent.BorderStyle = BorderStyle.FixedSingle;
            txtAcknowledgedStudent.Font = new Font("Segoe UI", 10F);
            txtAcknowledgedStudent.Location = new Point(34, 256);
            txtAcknowledgedStudent.Name = "txtAcknowledgedStudent";
            txtAcknowledgedStudent.Size = new Size(912, 25);
            txtAcknowledgedStudent.TabIndex = 3;
            // 
            // acknowledgmentText
            // 
            acknowledgmentText.Font = new Font("Segoe UI", 10F);
            acknowledgmentText.ForeColor = Color.FromArgb(30, 35, 40);
            acknowledgmentText.Location = new Point(34, 284);
            acknowledgmentText.Name = "acknowledgmentText";
            acknowledgmentText.Size = new Size(912, 194);
            acknowledgmentText.TabIndex = 4;
            acknowledgmentText.Text = resources.GetString("acknowledgmentText.Text");
            // 
            // grpStudentReview
            // 
            grpStudentReview.Controls.Add(grpStudentReviewQuestion);
            grpStudentReview.Controls.Add(grpStudentReviewYes);
            grpStudentReview.Controls.Add(grpStudentReviewNo);
            grpStudentReview.Location = new Point(34, 481);
            grpStudentReview.Name = "grpStudentReview";
            grpStudentReview.Size = new Size(420, 55);
            grpStudentReview.TabIndex = 5;
            // 
            // grpStudentReviewQuestion
            // 
            grpStudentReviewQuestion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpStudentReviewQuestion.ForeColor = Color.FromArgb(30, 35, 40);
            grpStudentReviewQuestion.Location = new Point(3, 9);
            grpStudentReviewQuestion.Name = "grpStudentReviewQuestion";
            grpStudentReviewQuestion.Size = new Size(300, 37);
            grpStudentReviewQuestion.TabIndex = 0;
            grpStudentReviewQuestion.Text = "I have reviewed the information in the form as well as the evidence:";
            // 
            // grpStudentReviewYes
            // 
            grpStudentReviewYes.Location = new Point(304, 3);
            grpStudentReviewYes.Name = "grpStudentReviewYes";
            grpStudentReviewYes.Size = new Size(54, 25);
            grpStudentReviewYes.TabIndex = 1;
            grpStudentReviewYes.Text = "Yes";
            // 
            // grpStudentReviewNo
            // 
            grpStudentReviewNo.Location = new Point(360, 3);
            grpStudentReviewNo.Name = "grpStudentReviewNo";
            grpStudentReviewNo.Size = new Size(55, 25);
            grpStudentReviewNo.TabIndex = 2;
            grpStudentReviewNo.Text = "No";
            // 
            // studentCommentsNote
            // 
            studentCommentsNote.BackColor = Color.DarkGray;
            studentCommentsNote.Font = new Font("Segoe UI", 10F);
            studentCommentsNote.ForeColor = Color.FromArgb(30, 35, 40);
            studentCommentsNote.Location = new Point(455, 481);
            studentCommentsNote.Name = "studentCommentsNote";
            studentCommentsNote.Size = new Size(491, 55);
            studentCommentsNote.TabIndex = 6;
            studentCommentsNote.Text = "Further comments may be added on Page 5 to explain your case.";
            // 
            // txtMyTRUEmailLabel
            // 
            txtMyTRUEmailLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtMyTRUEmailLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtMyTRUEmailLabel.Location = new Point(40, 543);
            txtMyTRUEmailLabel.Name = "txtMyTRUEmailLabel";
            txtMyTRUEmailLabel.Size = new Size(120, 21);
            txtMyTRUEmailLabel.TabIndex = 7;
            txtMyTRUEmailLabel.Text = "MyTRU email*";
            // 
            // txtMyTRUEmail
            // 
            txtMyTRUEmail.BorderStyle = BorderStyle.FixedSingle;
            txtMyTRUEmail.Font = new Font("Segoe UI", 10F);
            txtMyTRUEmail.Location = new Point(34, 539);
            txtMyTRUEmail.Multiline = true;
            txtMyTRUEmail.Name = "txtMyTRUEmail";
            txtMyTRUEmail.Size = new Size(490, 55);
            txtMyTRUEmail.TabIndex = 8;
            // 
            // txtStudentSignatureLabel
            // 
            txtStudentSignatureLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtStudentSignatureLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtStudentSignatureLabel.Location = new Point(40, 601);
            txtStudentSignatureLabel.Name = "txtStudentSignatureLabel";
            txtStudentSignatureLabel.Size = new Size(170, 21);
            txtStudentSignatureLabel.TabIndex = 9;
            txtStudentSignatureLabel.Text = "Signature of Student";
            // 
            // txtStudentSignature
            // 
            txtStudentSignature.BorderStyle = BorderStyle.FixedSingle;
            txtStudentSignature.Font = new Font("Segoe UI", 10F);
            txtStudentSignature.Location = new Point(34, 597);
            txtStudentSignature.Multiline = true;
            txtStudentSignature.Name = "txtStudentSignature";
            txtStudentSignature.Size = new Size(625, 63);
            txtStudentSignature.TabIndex = 10;
            // 
            // txtStudentDateLabel
            // 
            txtStudentDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtStudentDateLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtStudentDateLabel.Location = new Point(671, 601);
            txtStudentDateLabel.Name = "txtStudentDateLabel";
            txtStudentDateLabel.Size = new Size(268, 21);
            txtStudentDateLabel.TabIndex = 11;
            txtStudentDateLabel.Text = "Date (yyyy-mm-dd)";
            // 
            // txtStudentDate
            // 
            txtStudentDate.BorderStyle = BorderStyle.FixedSingle;
            txtStudentDate.Font = new Font("Segoe UI", 10F);
            txtStudentDate.Location = new Point(657, 597);
            txtStudentDate.Multiline = true;
            txtStudentDate.Name = "txtStudentDate";
            txtStudentDate.Size = new Size(289, 63);
            txtStudentDate.TabIndex = 12;
            // 
            // emailNote
            // 
            emailNote.Font = new Font("Segoe UI", 10F);
            emailNote.ForeColor = Color.FromArgb(30, 35, 40);
            emailNote.Location = new Point(34, 680);
            emailNote.Name = "emailNote";
            emailNote.Size = new Size(912, 38);
            emailNote.TabIndex = 13;
            emailNote.Text = "*All official correspondence from the committee will be sent to students at their @mytru.ca email address.";
            // 
            // stepThree
            // 
            stepThree.BackColor = Color.White;
            stepThree.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            stepThree.ForeColor = Color.Black;
            stepThree.Location = new Point(28, 728);
            stepThree.Name = "stepThree";
            stepThree.Padding = new Padding(8, 0, 0, 0);
            stepThree.Size = new Size(924, 32);
            stepThree.TabIndex = 14;
            stepThree.Text = "Step Three - To be completed by Faculty Member";
            stepThree.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // facultyFollowup
            // 
            facultyFollowup.BackColor = Color.Silver;
            facultyFollowup.Font = new Font("Segoe UI", 10F);
            facultyFollowup.ForeColor = Color.FromArgb(30, 35, 40);
            facultyFollowup.Location = new Point(34, 760);
            facultyFollowup.Name = "facultyFollowup";
            facultyFollowup.Size = new Size(912, 182);
            facultyFollowup.TabIndex = 15;
            facultyFollowup.Text = resources.GetString("facultyFollowup.Text");
            // 
            // txtFollowupFacultySignatureLabel
            // 
            txtFollowupFacultySignatureLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFollowupFacultySignatureLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtFollowupFacultySignatureLabel.Location = new Point(40, 951);
            txtFollowupFacultySignatureLabel.Name = "txtFollowupFacultySignatureLabel";
            txtFollowupFacultySignatureLabel.Size = new Size(290, 21);
            txtFollowupFacultySignatureLabel.TabIndex = 16;
            txtFollowupFacultySignatureLabel.Text = "Signature of Faculty Member";
            txtFollowupFacultySignatureLabel.Click += txtFollowupFacultySignatureLabel_Click;
            // 
            // txtFollowupFacultySignature
            // 
            txtFollowupFacultySignature.BorderStyle = BorderStyle.FixedSingle;
            txtFollowupFacultySignature.Font = new Font("Segoe UI", 10F);
            txtFollowupFacultySignature.Location = new Point(34, 945);
            txtFollowupFacultySignature.Multiline = true;
            txtFollowupFacultySignature.Name = "txtFollowupFacultySignature";
            txtFollowupFacultySignature.Size = new Size(358, 51);
            txtFollowupFacultySignature.TabIndex = 17;
            // 
            // txtFollowupFacultyNameLabel
            // 
            txtFollowupFacultyNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFollowupFacultyNameLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtFollowupFacultyNameLabel.Location = new Point(394, 951);
            txtFollowupFacultyNameLabel.Name = "txtFollowupFacultyNameLabel";
            txtFollowupFacultyNameLabel.Size = new Size(185, 21);
            txtFollowupFacultyNameLabel.TabIndex = 18;
            txtFollowupFacultyNameLabel.Text = "Name of Faculty Member";
            // 
            // txtFollowupFacultyName
            // 
            txtFollowupFacultyName.BorderStyle = BorderStyle.FixedSingle;
            txtFollowupFacultyName.Font = new Font("Segoe UI", 10F);
            txtFollowupFacultyName.Location = new Point(386, 945);
            txtFollowupFacultyName.Multiline = true;
            txtFollowupFacultyName.Name = "txtFollowupFacultyName";
            txtFollowupFacultyName.Size = new Size(280, 51);
            txtFollowupFacultyName.TabIndex = 19;
            // 
            // txtFollowupFacultyDateLabel
            // 
            txtFollowupFacultyDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFollowupFacultyDateLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtFollowupFacultyDateLabel.Location = new Point(678, 950);
            txtFollowupFacultyDateLabel.Name = "txtFollowupFacultyDateLabel";
            txtFollowupFacultyDateLabel.Size = new Size(153, 21);
            txtFollowupFacultyDateLabel.TabIndex = 20;
            txtFollowupFacultyDateLabel.Text = "Date (yyyy-mm-dd)";
            // 
            // txtFollowupFacultyDate
            // 
            txtFollowupFacultyDate.BorderStyle = BorderStyle.FixedSingle;
            txtFollowupFacultyDate.Font = new Font("Segoe UI", 10F);
            txtFollowupFacultyDate.Location = new Point(657, 945);
            txtFollowupFacultyDate.Multiline = true;
            txtFollowupFacultyDate.Name = "txtFollowupFacultyDate";
            txtFollowupFacultyDate.Size = new Size(289, 51);
            txtFollowupFacultyDate.TabIndex = 21;
            // 
            // page2FormCode
            // 
            page2FormCode.Font = new Font("Segoe UI", 9F);
            page2FormCode.ForeColor = Color.FromArgb(30, 35, 40);
            page2FormCode.Location = new Point(28, 1038);
            page2FormCode.Name = "page2FormCode";
            page2FormCode.Size = new Size(924, 20);
            page2FormCode.TabIndex = 22;
            page2FormCode.Text = "FSD21001";
            page2FormCode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // page2Footer
            // 
            page2Footer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            page2Footer.ForeColor = Color.FromArgb(30, 35, 40);
            page2Footer.Location = new Point(28, 1058);
            page2Footer.Name = "page2Footer";
            page2Footer.Size = new Size(924, 25);
            page2Footer.TabIndex = 23;
            page2Footer.Text = "PAGE 2 of 5";
            page2Footer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage3
            // 
            tabPage3.AutoScroll = true;
            tabPage3.BackColor = Color.FromArgb(225, 229, 232);
            tabPage3.Controls.Add(page3);
            tabPage3.Location = new Point(4, 26);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(12);
            tabPage3.Size = new Size(1072, 723);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Page 3 - Chair / Dean";
            // 
            // page3
            // 
            page3.BackColor = Color.White;
            page3.BorderStyle = BorderStyle.FixedSingle;
            page3.Controls.Add(txtDeanCommentsLabel);
            page3.Controls.Add(txtDeanExplanationLabel);
            page3.Controls.Add(label4);
            page3.Controls.Add(txtChairDateLabel);
            page3.Controls.Add(label3);
            page3.Controls.Add(txtChairNameLabel);
            page3.Controls.Add(label2);
            page3.Controls.Add(txtChairSignatureLabel);
            page3.Controls.Add(txtChairCommentsLabel);
            page3.Controls.Add(stepFour);
            page3.Controls.Add(chairInstructions);
            page3.Controls.Add(grpChairAgreement);
            page3.Controls.Add(txtChairExplanationLabel);
            page3.Controls.Add(txtChairExplanation);
            page3.Controls.Add(txtChairComments);
            page3.Controls.Add(textBox4);
            page3.Controls.Add(txtChairSignature);
            page3.Controls.Add(textBox3);
            page3.Controls.Add(txtChairName);
            page3.Controls.Add(textBox2);
            page3.Controls.Add(txtChairDate);
            page3.Controls.Add(stepFive);
            page3.Controls.Add(deanInstructions);
            page3.Controls.Add(grpDeanAgreement);
            page3.Controls.Add(txtDeanExplanation);
            page3.Controls.Add(txtDeanComments);
            page3.Controls.Add(page3FormCode);
            page3.Controls.Add(page3Footer);
            page3.Location = new Point(12, 12);
            page3.Name = "page3";
            page3.Size = new Size(980, 1120);
            page3.TabIndex = 0;
            // 
            // stepFour
            // 
            stepFour.BackColor = Color.White;
            stepFour.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            stepFour.ForeColor = Color.Black;
            stepFour.Location = new Point(28, 26);
            stepFour.Name = "stepFour";
            stepFour.Padding = new Padding(8, 0, 0, 0);
            stepFour.Size = new Size(924, 32);
            stepFour.TabIndex = 0;
            stepFour.Text = "Step Four - To be completed by the Department Chair";
            stepFour.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chairInstructions
            // 
            chairInstructions.BackColor = Color.Silver;
            chairInstructions.Font = new Font("Segoe UI", 10F);
            chairInstructions.ForeColor = Color.FromArgb(30, 35, 40);
            chairInstructions.Location = new Point(34, 70);
            chairInstructions.Name = "chairInstructions";
            chairInstructions.Size = new Size(883, 157);
            chairInstructions.TabIndex = 1;
            chairInstructions.Text = resources.GetString("chairInstructions.Text");
            // 
            // grpChairAgreement
            // 
            grpChairAgreement.Controls.Add(grpChairAgreementQuestion);
            grpChairAgreement.Controls.Add(grpChairAgreementYes);
            grpChairAgreement.Controls.Add(grpChairAgreementNo);
            grpChairAgreement.Location = new Point(34, 253);
            grpChairAgreement.Name = "grpChairAgreement";
            grpChairAgreement.Size = new Size(420, 55);
            grpChairAgreement.TabIndex = 2;
            // 
            // grpChairAgreementQuestion
            // 
            grpChairAgreementQuestion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpChairAgreementQuestion.ForeColor = Color.FromArgb(30, 35, 40);
            grpChairAgreementQuestion.Location = new Point(5, 3);
            grpChairAgreementQuestion.Name = "grpChairAgreementQuestion";
            grpChairAgreementQuestion.Size = new Size(295, 40);
            grpChairAgreementQuestion.TabIndex = 0;
            grpChairAgreementQuestion.Text = "I agree with the particulars of the case described in this document:";
            // 
            // grpChairAgreementYes
            // 
            grpChairAgreementYes.Location = new Point(304, 3);
            grpChairAgreementYes.Name = "grpChairAgreementYes";
            grpChairAgreementYes.Size = new Size(54, 25);
            grpChairAgreementYes.TabIndex = 1;
            grpChairAgreementYes.Text = "Yes";
            // 
            // grpChairAgreementNo
            // 
            grpChairAgreementNo.Location = new Point(360, 3);
            grpChairAgreementNo.Name = "grpChairAgreementNo";
            grpChairAgreementNo.Size = new Size(55, 25);
            grpChairAgreementNo.TabIndex = 2;
            grpChairAgreementNo.Text = "No";
            // 
            // txtChairExplanationLabel
            // 
            txtChairExplanationLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtChairExplanationLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtChairExplanationLabel.Location = new Point(460, 257);
            txtChairExplanationLabel.Name = "txtChairExplanationLabel";
            txtChairExplanationLabel.Size = new Size(235, 21);
            txtChairExplanationLabel.TabIndex = 3;
            txtChairExplanationLabel.Text = "If you have checked No, please explain.";
            // 
            // txtChairExplanation
            // 
            txtChairExplanation.AcceptsReturn = true;
            txtChairExplanation.BorderStyle = BorderStyle.FixedSingle;
            txtChairExplanation.Font = new Font("Segoe UI", 10F);
            txtChairExplanation.Location = new Point(455, 253);
            txtChairExplanation.Multiline = true;
            txtChairExplanation.Name = "txtChairExplanation";
            txtChairExplanation.ScrollBars = ScrollBars.Vertical;
            txtChairExplanation.Size = new Size(462, 55);
            txtChairExplanation.TabIndex = 4;
            // 
            // txtChairCommentsLabel
            // 
            txtChairCommentsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtChairCommentsLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtChairCommentsLabel.Location = new Point(39, 318);
            txtChairCommentsLabel.Name = "txtChairCommentsLabel";
            txtChairCommentsLabel.Size = new Size(277, 21);
            txtChairCommentsLabel.TabIndex = 5;
            txtChairCommentsLabel.Text = "Comments";
            // 
            // txtChairComments
            // 
            txtChairComments.AcceptsReturn = true;
            txtChairComments.BorderStyle = BorderStyle.FixedSingle;
            txtChairComments.Font = new Font("Segoe UI", 10F);
            txtChairComments.Location = new Point(34, 314);
            txtChairComments.Multiline = true;
            txtChairComments.Name = "txtChairComments";
            txtChairComments.ScrollBars = ScrollBars.Vertical;
            txtChairComments.Size = new Size(883, 150);
            txtChairComments.TabIndex = 6;
            // 
            // txtChairSignatureLabel
            // 
            txtChairSignatureLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtChairSignatureLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtChairSignatureLabel.Location = new Point(39, 474);
            txtChairSignatureLabel.Name = "txtChairSignatureLabel";
            txtChairSignatureLabel.Size = new Size(235, 21);
            txtChairSignatureLabel.TabIndex = 7;
            txtChairSignatureLabel.Text = "Signature of Department Chair";
            txtChairSignatureLabel.Click += txtChairSignatureLabel_Click;
            // 
            // txtChairSignature
            // 
            txtChairSignature.BorderStyle = BorderStyle.FixedSingle;
            txtChairSignature.Font = new Font("Segoe UI", 10F);
            txtChairSignature.Location = new Point(34, 470);
            txtChairSignature.Multiline = true;
            txtChairSignature.Name = "txtChairSignature";
            txtChairSignature.Size = new Size(346, 53);
            txtChairSignature.TabIndex = 8;
            // 
            // txtChairNameLabel
            // 
            txtChairNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtChairNameLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtChairNameLabel.Location = new Point(386, 474);
            txtChairNameLabel.Name = "txtChairNameLabel";
            txtChairNameLabel.Size = new Size(174, 21);
            txtChairNameLabel.TabIndex = 9;
            txtChairNameLabel.Text = "Name of Department Chair";
            // 
            // txtChairName
            // 
            txtChairName.BorderStyle = BorderStyle.FixedSingle;
            txtChairName.Font = new Font("Segoe UI", 10F);
            txtChairName.Location = new Point(380, 470);
            txtChairName.Multiline = true;
            txtChairName.Name = "txtChairName";
            txtChairName.Size = new Size(286, 53);
            txtChairName.TabIndex = 10;
            // 
            // txtChairDateLabel
            // 
            txtChairDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtChairDateLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtChairDateLabel.Location = new Point(678, 474);
            txtChairDateLabel.Name = "txtChairDateLabel";
            txtChairDateLabel.Size = new Size(152, 21);
            txtChairDateLabel.TabIndex = 11;
            txtChairDateLabel.Text = "Date (yyyy-mm-dd)";
            // 
            // txtChairDate
            // 
            txtChairDate.BorderStyle = BorderStyle.FixedSingle;
            txtChairDate.Font = new Font("Segoe UI", 10F);
            txtChairDate.Location = new Point(660, 470);
            txtChairDate.Multiline = true;
            txtChairDate.Name = "txtChairDate";
            txtChairDate.Size = new Size(257, 53);
            txtChairDate.TabIndex = 12;
            // 
            // stepFive
            // 
            stepFive.BackColor = Color.White;
            stepFive.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            stepFive.ForeColor = Color.Black;
            stepFive.Location = new Point(28, 535);
            stepFive.Name = "stepFive";
            stepFive.Padding = new Padding(8, 0, 0, 0);
            stepFive.Size = new Size(924, 32);
            stepFive.TabIndex = 13;
            stepFive.Text = "Step Five - To be completed by the Dean";
            stepFive.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // deanInstructions
            // 
            deanInstructions.BackColor = Color.Silver;
            deanInstructions.Font = new Font("Segoe UI", 10F);
            deanInstructions.ForeColor = Color.FromArgb(30, 35, 40);
            deanInstructions.Location = new Point(34, 567);
            deanInstructions.Name = "deanInstructions";
            deanInstructions.Size = new Size(883, 270);
            deanInstructions.TabIndex = 14;
            deanInstructions.Text = resources.GetString("deanInstructions.Text");
            // 
            // grpDeanAgreement
            // 
            grpDeanAgreement.Controls.Add(grpDeanAgreementQuestion);
            grpDeanAgreement.Controls.Add(grpDeanAgreementYes);
            grpDeanAgreement.Controls.Add(grpDeanAgreementNo);
            grpDeanAgreement.Location = new Point(34, 849);
            grpDeanAgreement.Name = "grpDeanAgreement";
            grpDeanAgreement.Size = new Size(428, 78);
            grpDeanAgreement.TabIndex = 15;
            // 
            // grpDeanAgreementQuestion
            // 
            grpDeanAgreementQuestion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpDeanAgreementQuestion.ForeColor = Color.FromArgb(30, 35, 40);
            grpDeanAgreementQuestion.Location = new Point(5, 9);
            grpDeanAgreementQuestion.Name = "grpDeanAgreementQuestion";
            grpDeanAgreementQuestion.Size = new Size(293, 45);
            grpDeanAgreementQuestion.TabIndex = 0;
            grpDeanAgreementQuestion.Text = "I agree with the particulars of the case described in this document:";
            // 
            // grpDeanAgreementYes
            // 
            grpDeanAgreementYes.Location = new Point(304, 3);
            grpDeanAgreementYes.Name = "grpDeanAgreementYes";
            grpDeanAgreementYes.Size = new Size(54, 25);
            grpDeanAgreementYes.TabIndex = 1;
            grpDeanAgreementYes.Text = "Yes";
            // 
            // grpDeanAgreementNo
            // 
            grpDeanAgreementNo.Location = new Point(360, 3);
            grpDeanAgreementNo.Name = "grpDeanAgreementNo";
            grpDeanAgreementNo.Size = new Size(55, 25);
            grpDeanAgreementNo.TabIndex = 2;
            grpDeanAgreementNo.Text = "No";
            // 
            // txtDeanExplanationLabel
            // 
            txtDeanExplanationLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtDeanExplanationLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtDeanExplanationLabel.Location = new Point(462, 852);
            txtDeanExplanationLabel.Name = "txtDeanExplanationLabel";
            txtDeanExplanationLabel.Size = new Size(233, 21);
            txtDeanExplanationLabel.TabIndex = 16;
            txtDeanExplanationLabel.Text = "If you have checked No, please explain.";
            // 
            // txtDeanExplanation
            // 
            txtDeanExplanation.AcceptsReturn = true;
            txtDeanExplanation.BorderStyle = BorderStyle.FixedSingle;
            txtDeanExplanation.Font = new Font("Segoe UI", 10F);
            txtDeanExplanation.Location = new Point(460, 849);
            txtDeanExplanation.Multiline = true;
            txtDeanExplanation.Name = "txtDeanExplanation";
            txtDeanExplanation.ScrollBars = ScrollBars.Vertical;
            txtDeanExplanation.Size = new Size(457, 78);
            txtDeanExplanation.TabIndex = 17;
            // 
            // txtDeanCommentsLabel
            // 
            txtDeanCommentsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtDeanCommentsLabel.ForeColor = Color.FromArgb(30, 35, 40);
            txtDeanCommentsLabel.Location = new Point(39, 933);
            txtDeanCommentsLabel.Name = "txtDeanCommentsLabel";
            txtDeanCommentsLabel.Size = new Size(117, 21);
            txtDeanCommentsLabel.TabIndex = 18;
            txtDeanCommentsLabel.Text = "Comments";
            // 
            // txtDeanComments
            // 
            txtDeanComments.AcceptsReturn = true;
            txtDeanComments.BorderStyle = BorderStyle.FixedSingle;
            txtDeanComments.Font = new Font("Segoe UI", 10F);
            txtDeanComments.Location = new Point(34, 929);
            txtDeanComments.Multiline = true;
            txtDeanComments.Name = "txtDeanComments";
            txtDeanComments.ScrollBars = ScrollBars.Vertical;
            txtDeanComments.Size = new Size(883, 82);
            txtDeanComments.TabIndex = 19;
            // 
            // page3FormCode
            // 
            page3FormCode.Font = new Font("Segoe UI", 9F);
            page3FormCode.ForeColor = Color.FromArgb(30, 35, 40);
            page3FormCode.Location = new Point(28, 1071);
            page3FormCode.Name = "page3FormCode";
            page3FormCode.Size = new Size(924, 20);
            page3FormCode.TabIndex = 26;
            page3FormCode.Text = "FSD21001";
            page3FormCode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // page3Footer
            // 
            page3Footer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            page3Footer.ForeColor = Color.FromArgb(30, 35, 40);
            page3Footer.Location = new Point(28, 1091);
            page3Footer.Name = "page3Footer";
            page3Footer.Size = new Size(924, 25);
            page3Footer.TabIndex = 27;
            page3Footer.Text = "PAGE 3 of 5";
            page3Footer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage4
            // 
            tabPage4.AutoScroll = true;
            tabPage4.BackColor = Color.FromArgb(225, 229, 232);
            tabPage4.Controls.Add(page4);
            tabPage4.Location = new Point(4, 26);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(12);
            tabPage4.Size = new Size(1072, 723);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Page 4 - Faculty comments";
            // 
            // page4
            // 
            page4.BackColor = Color.White;
            page4.BorderStyle = BorderStyle.FixedSingle;
            page4.Controls.Add(commentsTitle4);
            page4.Controls.Add(txtFacultyComments);
            page4.Controls.Add(page4FormCode);
            page4.Controls.Add(page4Footer);
            page4.Location = new Point(12, 12);
            page4.Name = "page4";
            page4.Size = new Size(980, 1150);
            page4.TabIndex = 0;
            // 
            // commentsTitle4
            // 
            commentsTitle4.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            commentsTitle4.ForeColor = Color.FromArgb(30, 35, 40);
            commentsTitle4.Location = new Point(28, 25);
            commentsTitle4.Name = "commentsTitle4";
            commentsTitle4.Size = new Size(924, 38);
            commentsTitle4.TabIndex = 0;
            commentsTitle4.Text = "Faculty Member Comments";
            // 
            // txtFacultyComments
            // 
            txtFacultyComments.AcceptsReturn = true;
            txtFacultyComments.BorderStyle = BorderStyle.FixedSingle;
            txtFacultyComments.Font = new Font("Segoe UI", 11F);
            txtFacultyComments.Location = new Point(28, 78);
            txtFacultyComments.Multiline = true;
            txtFacultyComments.Name = "txtFacultyComments";
            txtFacultyComments.ScrollBars = ScrollBars.Vertical;
            txtFacultyComments.Size = new Size(924, 990);
            txtFacultyComments.TabIndex = 1;
            // 
            // page4FormCode
            // 
            page4FormCode.Font = new Font("Segoe UI", 9F);
            page4FormCode.ForeColor = Color.FromArgb(30, 35, 40);
            page4FormCode.Location = new Point(28, 1090);
            page4FormCode.Name = "page4FormCode";
            page4FormCode.Size = new Size(924, 20);
            page4FormCode.TabIndex = 2;
            page4FormCode.Text = "FSD21001";
            page4FormCode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // page4Footer
            // 
            page4Footer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            page4Footer.ForeColor = Color.FromArgb(30, 35, 40);
            page4Footer.Location = new Point(28, 1110);
            page4Footer.Name = "page4Footer";
            page4Footer.Size = new Size(924, 25);
            page4Footer.TabIndex = 3;
            page4Footer.Text = "PAGE 4 of 5";
            page4Footer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage5
            // 
            tabPage5.AutoScroll = true;
            tabPage5.BackColor = Color.FromArgb(225, 229, 232);
            tabPage5.Controls.Add(page5);
            tabPage5.Location = new Point(4, 26);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(12);
            tabPage5.Size = new Size(1072, 723);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Page 5 - Student comments";
            // 
            // page5
            // 
            page5.BackColor = Color.White;
            page5.BorderStyle = BorderStyle.FixedSingle;
            page5.Controls.Add(commentsTitle5);
            page5.Controls.Add(txtStudentComments);
            page5.Controls.Add(page5FormCode);
            page5.Controls.Add(page5Footer);
            page5.Location = new Point(12, 12);
            page5.Name = "page5";
            page5.Size = new Size(980, 1150);
            page5.TabIndex = 0;
            // 
            // commentsTitle5
            // 
            commentsTitle5.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            commentsTitle5.ForeColor = Color.FromArgb(30, 35, 40);
            commentsTitle5.Location = new Point(28, 25);
            commentsTitle5.Name = "commentsTitle5";
            commentsTitle5.Size = new Size(924, 38);
            commentsTitle5.TabIndex = 0;
            commentsTitle5.Text = "Student Comments";
            // 
            // txtStudentComments
            // 
            txtStudentComments.AcceptsReturn = true;
            txtStudentComments.BorderStyle = BorderStyle.FixedSingle;
            txtStudentComments.Font = new Font("Segoe UI", 11F);
            txtStudentComments.Location = new Point(28, 78);
            txtStudentComments.Multiline = true;
            txtStudentComments.Name = "txtStudentComments";
            txtStudentComments.ScrollBars = ScrollBars.Vertical;
            txtStudentComments.Size = new Size(924, 990);
            txtStudentComments.TabIndex = 1;
            // 
            // page5FormCode
            // 
            page5FormCode.Font = new Font("Segoe UI", 9F);
            page5FormCode.ForeColor = Color.FromArgb(30, 35, 40);
            page5FormCode.Location = new Point(28, 1090);
            page5FormCode.Name = "page5FormCode";
            page5FormCode.Size = new Size(924, 20);
            page5FormCode.TabIndex = 2;
            page5FormCode.Text = "FSD21001";
            page5FormCode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // page5Footer
            // 
            page5Footer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            page5Footer.ForeColor = Color.FromArgb(30, 35, 40);
            page5Footer.Location = new Point(28, 1110);
            page5Footer.Name = "page5Footer";
            page5Footer.Size = new Size(924, 25);
            page5Footer.TabIndex = 3;
            page5Footer.Text = "PAGE 5 of 5";
            page5Footer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // stepTwo
            // 
            stepTwo.BackColor = Color.White;
            stepTwo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            stepTwo.ForeColor = Color.Black;
            stepTwo.Location = new Point(28, 26);
            stepTwo.Name = "stepTwo";
            stepTwo.Padding = new Padding(8, 0, 0, 0);
            stepTwo.Size = new Size(924, 32);
            stepTwo.TabIndex = 0;
            stepTwo.Text = "Step Two - To be completed by Student within seven (7) days of receipt";
            stepTwo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ScrollBar;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(521, 539);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(425, 55);
            textBox1.TabIndex = 8;
            // 
            // label1
            // 
            label1.BackColor = Color.Silver;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 35, 40);
            label1.Location = new Point(530, 543);
            label1.Name = "label1";
            label1.Size = new Size(392, 51);
            label1.TabIndex = 9;
            label1.Text = "A copy of this documentation will be sent to\r\nthe student by the Recording Secretary for the\r\nAcademic integrity committee.";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(660, 1014);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(257, 53);
            textBox2.TabIndex = 12;
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.Location = new Point(380, 1014);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(286, 53);
            textBox3.TabIndex = 10;
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Font = new Font("Segoe UI", 10F);
            textBox4.Location = new Point(34, 1014);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(346, 53);
            textBox4.TabIndex = 8;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 35, 40);
            label2.Location = new Point(39, 1021);
            label2.Name = "label2";
            label2.Size = new Size(235, 21);
            label2.TabIndex = 7;
            label2.Text = "Signature of Dean";
            label2.Click += txtChairSignatureLabel_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 35, 40);
            label3.Location = new Point(386, 1021);
            label3.Name = "label3";
            label3.Size = new Size(174, 21);
            label3.TabIndex = 9;
            label3.Text = "Name of Dean";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(30, 35, 40);
            label4.Location = new Point(678, 1021);
            label4.Name = "label4";
            label4.Size = new Size(152, 21);
            label4.TabIndex = 11;
            label4.Text = "Date (yyyy-mm-dd)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 850);
            Controls.Add(tabControl1);
            Controls.Add(toolbar);
            MinimumSize = new Size(1030, 620);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Academic Integrity Policy ED 5-0 - Case Report Form";
            Load += Form1_Load;
            toolbar.ResumeLayout(false);
            toolbar.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            page1.ResumeLayout(false);
            page1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPage2.ResumeLayout(false);
            page2.ResumeLayout(false);
            page2.PerformLayout();
            grpStudentReview.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            page3.ResumeLayout(false);
            page3.PerformLayout();
            grpChairAgreement.ResumeLayout(false);
            grpDeanAgreement.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            page4.ResumeLayout(false);
            page4.PerformLayout();
            tabPage5.ResumeLayout(false);
            page5.ResumeLayout(false);
            page5.PerformLayout();
            ResumeLayout(false);
        }
        #endregion

        private Panel toolbar = null!;
        private Label recordIDLabel = null!;
        private TextBox txtRecordID = null!;
        private Label searchLabel = null!;
        private ComboBox cmbSearchBy = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private Button btnNew = null!;
        private Button btnUpdate = null!;
        private Button btnSave = null!;
        private Button btnDelete = null!;
        private Button btnCancel = null!;
        private Button btnLogin = null!;
        private Button btnRegister = null!;
        private Button btnLogout = null!;
        private TabControl tabControl1 = null!;
        private TabPage tabPage1 = null!;
        private Panel page1 = null!;
        private TabPage tabPage2 = null!;
        private Panel page2 = null!;
        private TabPage tabPage3 = null!;
        private Panel page3 = null!;
        private TabPage tabPage4 = null!;
        private Panel page4 = null!;
        private TabPage tabPage5 = null!;
        private Panel page5 = null!;
        private Label osaLabel = null!;
        private TextBox txtOSA = null!;
        private Label university = null!;
        private Label address = null!;
        private Label policyTitle = null!;
        private Label caseTitle = null!;
        private Label printNote = null!;
        private Label stepOne = null!;
        private Label facultyInstructions = null!;
        private Label txtStudentNameLabel = null!;
        private TextBox txtStudentName = null!;
        private Label txtStudentIDLabel = null!;
        private TextBox txtStudentID = null!;
        private Label txtStudentEmailLabel = null!;
        private TextBox txtStudentEmail = null!;
        private Label txtFacultyNameLabel = null!;
        private TextBox txtFacultyName = null!;
        private Label txtCaseDateLabel = null!;
        private TextBox txtCaseDate = null!;
        private Label txtCourseNameLabel = null!;
        private TextBox txtCourseName = null!;
        private Label txtCourseNumberLabel = null!;
        private TextBox txtCourseNumber = null!;
        private Label txtAssignmentLabel = null!;
        private TextBox txtAssignment = null!;
        private Label txtDepartmentLabel = null!;
        private TextBox txtDepartment = null!;
        private Label txtTermIDLabel = null!;
        private TextBox txtTermID = null!;
        private Label txtViolationLabel = null!;
        private TextBox txtViolation = null!;
        private Label sanctionGuidance = null!;
        private Label txtInitialFacultySignatureLabel = null!;
        private TextBox txtInitialFacultySignature = null!;
        private Label txtInitialFacultyNameLabel = null!;
        private TextBox txtInitialFacultyName = null!;
        private Label txtInitialFacultyDateLabel = null!;
        private TextBox txtInitialFacultyDate = null!;
        private Label page1FormCode = null!;
        private Label page1Footer = null!;
        private Label studentInstructions = null!;
        private Label txtAcknowledgedStudentLabel = null!;
        private TextBox txtAcknowledgedStudent = null!;
        private Label acknowledgmentText = null!;
        private Panel grpStudentReview = null!;
        private Label grpStudentReviewQuestion = null!;
        private RadioButton grpStudentReviewYes = null!;
        private RadioButton grpStudentReviewNo = null!;
        private Label studentCommentsNote = null!;
        private Label txtMyTRUEmailLabel = null!;
        private TextBox txtMyTRUEmail = null!;
        private Label txtStudentSignatureLabel = null!;
        private TextBox txtStudentSignature = null!;
        private Label txtStudentDateLabel = null!;
        private TextBox txtStudentDate = null!;
        private Label emailNote = null!;
        private Label stepThree = null!;
        private Label facultyFollowup = null!;
        private Label txtFollowupFacultySignatureLabel = null!;
        private TextBox txtFollowupFacultySignature = null!;
        private Label txtFollowupFacultyNameLabel = null!;
        private TextBox txtFollowupFacultyName = null!;
        private Label txtFollowupFacultyDateLabel = null!;
        private TextBox txtFollowupFacultyDate = null!;
        private Label page2FormCode = null!;
        private Label page2Footer = null!;
        private Label stepFour = null!;
        private Label chairInstructions = null!;
        private Panel grpChairAgreement = null!;
        private Label grpChairAgreementQuestion = null!;
        private RadioButton grpChairAgreementYes = null!;
        private RadioButton grpChairAgreementNo = null!;
        private Label txtChairExplanationLabel = null!;
        private TextBox txtChairExplanation = null!;
        private Label txtChairCommentsLabel = null!;
        private TextBox txtChairComments = null!;
        private Label txtChairSignatureLabel = null!;
        private TextBox txtChairSignature = null!;
        private Label txtChairNameLabel = null!;
        private TextBox txtChairName = null!;
        private Label txtChairDateLabel = null!;
        private TextBox txtChairDate = null!;
        private Label stepFive = null!;
        private Label deanInstructions = null!;
        private Panel grpDeanAgreement = null!;
        private Label grpDeanAgreementQuestion = null!;
        private RadioButton grpDeanAgreementYes = null!;
        private RadioButton grpDeanAgreementNo = null!;
        private Label txtDeanExplanationLabel = null!;
        private TextBox txtDeanExplanation = null!;
        private Label txtDeanCommentsLabel = null!;
        private TextBox txtDeanComments = null!;
        private Label page3FormCode = null!;
        private Label page3Footer = null!;
        private Label commentsTitle4 = null!;
        private TextBox txtFacultyComments = null!;
        private Label page4FormCode = null!;
        private Label page4Footer = null!;
        private Label commentsTitle5 = null!;
        private TextBox txtStudentComments = null!;
        private Label page5FormCode = null!;
        private Label page5Footer = null!;
        private PictureBox pictureBox1;
        private Label stepTwo;
        private Label label1;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
    }
}

