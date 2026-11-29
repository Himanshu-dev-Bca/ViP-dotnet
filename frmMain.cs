namespace Khata
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            InitializeCustomUI();
        }

        private void InitializeCustomUI()
        {
            // ===== FORM SETTINGS =====
            // Set the main window size, title, and dark background colour
            this.Text = "Knowledge Graph Learning Studio";
            this.ClientSize = new Size(1200, 700);
            this.BackColor = Color.FromArgb(30, 30, 46);        // #1E1E2E dark background
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            // ===== COLOUR VARIABLES =====
            // Store theme colours in variables so we can reuse them easily
            Color bgDark = Color.FromArgb(30, 30, 46);           // #1E1E2E - form background
            Color bgPanel = Color.FromArgb(24, 24, 37);          // #181825 - panel background
            Color accent = Color.FromArgb(124, 58, 237);         // #7C3AED - buttons / accent
            Color linkBlue = Color.FromArgb(137, 180, 250);      // #89B4FA - edges / links
            Color textColour = Color.FromArgb(205, 214, 244);    // #CDD6F4 - text colour

            // ========================================================
            // MENU STRIP - The main menu bar at the top of the window
            // Provides standard menus: File, Edit, View, Help
            // ========================================================
            MenuStrip menuMain = new MenuStrip();
            menuMain.BackColor = bgPanel;
            menuMain.ForeColor = textColour;
            menuMain.Dock = DockStyle.Top;

            // File menu with common options
            ToolStripMenuItem menuFile = new ToolStripMenuItem("File");
            menuFile.DropDownItems.Add("New Knowledge Map");
            menuFile.DropDownItems.Add("Open Map");
            menuFile.DropDownItems.Add("-");   // separator
            menuFile.DropDownItems.Add("Exit");

            // Edit menu
            ToolStripMenuItem menuEdit = new ToolStripMenuItem("Edit");
            menuEdit.DropDownItems.Add("Undo");
            menuEdit.DropDownItems.Add("Redo");

            // View menu
            ToolStripMenuItem menuView = new ToolStripMenuItem("View");
            menuView.DropDownItems.Add("Zoom In");
            menuView.DropDownItems.Add("Zoom Out");
            menuView.DropDownItems.Add("Reset View");

            // Help menu
            ToolStripMenuItem menuHelp = new ToolStripMenuItem("Help");
            menuHelp.DropDownItems.Add("About");

            menuMain.Items.Add(menuFile);
            menuMain.Items.Add(menuEdit);
            menuMain.Items.Add(menuView);
            menuMain.Items.Add(menuHelp);

            // ========================================================
            // TOOL STRIP - A toolbar with quick-access buttons
            // Gives one-click access to Add Concept, Link, Delete, Zoom
            // ========================================================
            ToolStrip toolBar = new ToolStrip();
            toolBar.BackColor = bgPanel;
            toolBar.ForeColor = textColour;
            toolBar.Dock = DockStyle.Top;
            toolBar.GripStyle = ToolStripGripStyle.Hidden;

            // Add Concept button
            ToolStripButton btnAddConcept = new ToolStripButton("Add Concept");
            btnAddConcept.ForeColor = textColour;

            // Link button - to connect two concepts
            ToolStripButton btnLink = new ToolStripButton("Link");
            btnLink.ForeColor = textColour;

            // Delete button - to remove a concept or link
            ToolStripButton btnDelete = new ToolStripButton("Delete");
            btnDelete.ForeColor = textColour;

            // Separator between groups of buttons
            ToolStripSeparator sep1 = new ToolStripSeparator();

            // Zoom In button
            ToolStripButton btnZoomIn = new ToolStripButton("Zoom In");
            btnZoomIn.ForeColor = textColour;

            // Zoom Out button
            ToolStripButton btnZoomOut = new ToolStripButton("Zoom Out");
            btnZoomOut.ForeColor = textColour;

            toolBar.Items.Add(btnAddConcept);
            toolBar.Items.Add(btnLink);
            toolBar.Items.Add(btnDelete);
            toolBar.Items.Add(sep1);
            toolBar.Items.Add(btnZoomIn);
            toolBar.Items.Add(btnZoomOut);

            // ========================================================
            // STATUS STRIP - A status bar at the bottom of the window
            // Shows helpful info like node count and current tool
            // ========================================================
            StatusStrip statusBar = new StatusStrip();
            statusBar.BackColor = bgPanel;
            statusBar.ForeColor = textColour;
            statusBar.Dock = DockStyle.Bottom;

            // Label showing how many nodes are on the graph
            ToolStripStatusLabel lblNodeCount = new ToolStripStatusLabel("Nodes: 5");
            lblNodeCount.ForeColor = textColour;

            // Label showing the current active tool
            ToolStripStatusLabel lblTool = new ToolStripStatusLabel("Tool: Select");
            lblTool.ForeColor = textColour;

            statusBar.Items.Add(lblNodeCount);
            statusBar.Items.Add(lblTool);

            // ========================================================
            // MAIN SPLIT CONTAINER - Splits the window into left and right
            // Left side = TreeView, Right side = another split (graph + properties)
            // ========================================================
            SplitContainer splitMain = new SplitContainer();
            splitMain.Dock = DockStyle.Fill;
            splitMain.SplitterDistance = 220;
            splitMain.BackColor = bgDark;
            splitMain.ForeColor = textColour;

            // ===== LEFT PANEL: TREEVIEW =====
            // TreeView shows concepts organised by subject like a folder structure
            // Students can see how concepts are grouped under each subject

            // Label above the TreeView
            Label lblExplorer = new Label();
            lblExplorer.Text = "📂 Concept Explorer";
            lblExplorer.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblExplorer.ForeColor = textColour;
            lblExplorer.BackColor = bgPanel;
            lblExplorer.Dock = DockStyle.Top;
            lblExplorer.Padding = new Padding(5);
            lblExplorer.AutoSize = true;

            TreeView treeConcepts = new TreeView();
            treeConcepts.Dock = DockStyle.Fill;
            treeConcepts.BackColor = bgPanel;
            treeConcepts.ForeColor = textColour;
            treeConcepts.Font = new Font("Segoe UI", 10);
            treeConcepts.BorderStyle = BorderStyle.None;

            // Sample data: Math subject with Algebra and Calculus children
            TreeNode nodeMath = new TreeNode("Math");
            nodeMath.Nodes.Add("Algebra");
            nodeMath.Nodes.Add("Calculus");
            nodeMath.Nodes.Add("Geometry");

            // Sample data: Physics subject with Mechanics child
            TreeNode nodePhysics = new TreeNode("Physics");
            nodePhysics.Nodes.Add("Mechanics");
            nodePhysics.Nodes.Add("Optics");

            treeConcepts.Nodes.Add(nodeMath);
            treeConcepts.Nodes.Add(nodePhysics);
            treeConcepts.ExpandAll();

            // Add TreeView and its label to the left panel
            splitMain.Panel1.BackColor = bgPanel;
            splitMain.Panel1.Controls.Add(treeConcepts);
            splitMain.Panel1.Controls.Add(lblExplorer);

            // ========================================================
            // RIGHT SIDE: Another SplitContainer for Graph + Properties
            // ========================================================
            SplitContainer splitRight = new SplitContainer();
            splitRight.Dock = DockStyle.Fill;
            splitRight.SplitterDistance = 580;
            splitRight.BackColor = bgDark;

            // ===== CENTRE: DRAWING PANEL (Knowledge Graph Canvas) =====
            // A Panel used as a canvas to draw the knowledge graph
            // We use the Paint event to draw circles (nodes) and lines (edges)

            // Label above the graph
            Label lblGraph = new Label();
            lblGraph.Text = "🔗 Knowledge Graph";
            lblGraph.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblGraph.ForeColor = textColour;
            lblGraph.BackColor = bgDark;
            lblGraph.Dock = DockStyle.Top;
            lblGraph.Padding = new Padding(5);
            lblGraph.AutoSize = true;

            Panel pnlGraph = new Panel();
            pnlGraph.Dock = DockStyle.Fill;
            pnlGraph.BackColor = bgDark;

            // Paint event handler - draws 5 sample nodes and connecting lines
            pnlGraph.Paint += (sender, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // --- SAMPLE NODE DATA ---
                // Each node has a name, X position, and Y position
                string[] nodeNames = { "Algebra", "Calculus", "Geometry", "Mechanics", "Optics" };
                int[] nodeX = { 120, 320, 220, 450, 500 };
                int[] nodeY = { 80, 80, 220, 180, 50 };
                int radius = 40;

                // --- DRAW EDGES (lines connecting related concepts) ---
                // Pen for drawing link lines in blue
                Pen penLink = new Pen(linkBlue, 2);

                // Algebra --> Calculus
                g.DrawLine(penLink, nodeX[0], nodeY[0], nodeX[1], nodeY[1]);
                // Algebra --> Geometry
                g.DrawLine(penLink, nodeX[0], nodeY[0], nodeX[2], nodeY[2]);
                // Calculus --> Mechanics
                g.DrawLine(penLink, nodeX[1], nodeY[1], nodeX[3], nodeY[3]);
                // Calculus --> Geometry
                g.DrawLine(penLink, nodeX[1], nodeY[1], nodeX[2], nodeY[2]);
                // Mechanics --> Optics
                g.DrawLine(penLink, nodeX[3], nodeY[3], nodeX[4], nodeY[4]);

                // --- DRAW NODES (circles with names inside) ---
                // Brush for filling circles with accent colour
                SolidBrush brushNode = new SolidBrush(accent);
                SolidBrush brushText = new SolidBrush(Color.White);
                Font fontNode = new Font("Segoe UI", 9, FontStyle.Bold);

                // StringFormat to centre text inside each circle
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < nodeNames.Length; i++)
                {
                    // Draw a filled circle for each node
                    g.FillEllipse(brushNode, nodeX[i] - radius, nodeY[i] - radius, radius * 2, radius * 2);

                    // Draw the node name centred inside the circle
                    RectangleF textRect = new RectangleF(nodeX[i] - radius, nodeY[i] - radius, radius * 2, radius * 2);
                    g.DrawString(nodeNames[i], fontNode, brushText, textRect, sf);
                }

                // Clean up drawing tools
                penLink.Dispose();
                brushNode.Dispose();
                brushText.Dispose();
                fontNode.Dispose();
            };

            splitRight.Panel1.Controls.Add(pnlGraph);
            splitRight.Panel1.Controls.Add(lblGraph);

            // ===== RIGHT PANEL: PROPERTIES PANEL =====
            // Shows details of the selected node so the user can edit them
            // Contains: Name TextBox, Category ComboBox, Difficulty ComboBox,
            //           Notes RichTextBox, and a Save Button

            Panel pnlProperties = new Panel();
            pnlProperties.Dock = DockStyle.Fill;
            pnlProperties.BackColor = bgPanel;
            pnlProperties.AutoScroll = true;
            pnlProperties.Padding = new Padding(12);

            // Title label for the properties panel
            Label lblPropsTitle = new Label();
            lblPropsTitle.Text = "📝 Properties";
            lblPropsTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblPropsTitle.ForeColor = textColour;
            lblPropsTitle.Location = new Point(12, 10);
            lblPropsTitle.AutoSize = true;

            // --- Name Label and TextBox ---
            // TextBox for entering or editing the concept name
            Label lblName = new Label();
            lblName.Text = "Name";
            lblName.ForeColor = textColour;
            lblName.Location = new Point(12, 50);
            lblName.AutoSize = true;

            TextBox txtName = new TextBox();
            txtName.Text = "Algebra";
            txtName.Location = new Point(12, 72);
            txtName.Width = 200;
            txtName.BackColor = bgDark;
            txtName.ForeColor = textColour;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10);

            // --- Category ComboBox ---
            // ComboBox lets the user pick a subject category from a list
            Label lblCategory = new Label();
            lblCategory.Text = "Category";
            lblCategory.ForeColor = textColour;
            lblCategory.Location = new Point(12, 110);
            lblCategory.AutoSize = true;

            ComboBox cmbCategory = new ComboBox();
            cmbCategory.Items.AddRange(new string[] { "Mathematics", "Physics", "Chemistry", "Biology", "Computer Science" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.Location = new Point(12, 132);
            cmbCategory.Width = 200;
            cmbCategory.BackColor = bgDark;
            cmbCategory.ForeColor = textColour;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 10);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // --- Difficulty ComboBox ---
            // ComboBox to set how hard the concept is
            Label lblDifficulty = new Label();
            lblDifficulty.Text = "Difficulty";
            lblDifficulty.ForeColor = textColour;
            lblDifficulty.Location = new Point(12, 172);
            lblDifficulty.AutoSize = true;

            ComboBox cmbDifficulty = new ComboBox();
            cmbDifficulty.Items.AddRange(new string[] { "Beginner", "Intermediate", "Advanced" });
            cmbDifficulty.SelectedIndex = 0;
            cmbDifficulty.Location = new Point(12, 194);
            cmbDifficulty.Width = 200;
            cmbDifficulty.BackColor = bgDark;
            cmbDifficulty.ForeColor = textColour;
            cmbDifficulty.FlatStyle = FlatStyle.Flat;
            cmbDifficulty.Font = new Font("Segoe UI", 10);
            cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;

            // --- Notes RichTextBox ---
            // RichTextBox for writing longer notes about the concept
            Label lblNotes = new Label();
            lblNotes.Text = "Notes";
            lblNotes.ForeColor = textColour;
            lblNotes.Location = new Point(12, 234);
            lblNotes.AutoSize = true;

            RichTextBox rtbNotes = new RichTextBox();
            rtbNotes.Text = "Algebra deals with symbols and the rules for manipulating those symbols.";
            rtbNotes.Location = new Point(12, 256);
            rtbNotes.Width = 200;
            rtbNotes.Height = 120;
            rtbNotes.BackColor = bgDark;
            rtbNotes.ForeColor = textColour;
            rtbNotes.BorderStyle = BorderStyle.None;
            rtbNotes.Font = new Font("Segoe UI", 10);

            // --- Save Button ---
            // Button to save changes (UI only, does nothing real)
            Button btnSave = new Button();
            btnSave.Text = "💾 Save";
            btnSave.Location = new Point(12, 395);
            btnSave.Width = 200;
            btnSave.Height = 38;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = accent;
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;

            // Simple click handler - shows a message box (no real saving)
            btnSave.Click += (sender, e) =>
            {
                MessageBox.Show("Properties saved!", "Knowledge Graph Studio",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // Add all property controls to the properties panel
            pnlProperties.Controls.Add(btnSave);
            pnlProperties.Controls.Add(rtbNotes);
            pnlProperties.Controls.Add(lblNotes);
            pnlProperties.Controls.Add(cmbDifficulty);
            pnlProperties.Controls.Add(lblDifficulty);
            pnlProperties.Controls.Add(cmbCategory);
            pnlProperties.Controls.Add(lblCategory);
            pnlProperties.Controls.Add(txtName);
            pnlProperties.Controls.Add(lblName);
            pnlProperties.Controls.Add(lblPropsTitle);

            // Add properties panel to the right side of the second split
            splitRight.Panel2.Controls.Add(pnlProperties);

            // ========================================================
            // ADD EVERYTHING TO THE FORM
            // Order matters: controls added last appear on top
            // Dock.Fill controls must be added first
            // ========================================================
            splitMain.Panel2.Controls.Add(splitRight);

            this.Controls.Add(splitMain);
            this.Controls.Add(toolBar);
            this.Controls.Add(menuMain);
            this.Controls.Add(statusBar);

            // Tell the form that menuMain is the main menu strip
            this.MainMenuStrip = menuMain;
        }
    }
}
