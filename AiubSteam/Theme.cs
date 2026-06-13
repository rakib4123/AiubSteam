using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace AiubSteam
{
    /// <summary>
    /// Central, low-risk theming + animation layer for the whole app.
    ///
    /// Call <see cref="Apply(Form)"/> once from a form's constructor (right after
    /// InitializeComponent). It restyles controls to the AIUB brand palette,
    /// flattens/rounds buttons with hover &amp; press effects, modernises text boxes
    /// (with focus highlight) and data grids, drops soft shadows behind card panels,
    /// animates the form in with a fade + slide, and proportionally scales the
    /// layout on resize. Everything is wrapped in try/catch so a styling glitch can
    /// never crash the app, and designer colours / background images are preserved.
    /// </summary>
    public static class Theme
    {
        // ---- AIUB brand palette (matched to aiub.edu) ---------------------------
        public static readonly Color Primary      = Color.FromArgb(11, 45, 95);    // AIUB deep navy
        public static readonly Color PrimaryDark  = Color.FromArgb(7, 30, 66);
        public static readonly Color PrimaryHover  = Color.FromArgb(24, 72, 140);
        public static readonly Color LinkBlue      = Color.FromArgb(21, 101, 170); // brighter site blue
        public static readonly Color Slate         = Color.FromArgb(71, 85, 105);  // navigation buttons
        public static readonly Color SlateHover     = Color.FromArgb(51, 63, 82);
        public static readonly Color Accent        = Color.FromArgb(200, 16, 46);  // AIUB red
        public static readonly Color AccentHover   = Color.FromArgb(160, 12, 36);
        public static readonly Color Gold          = Color.FromArgb(242, 182, 0);
        public static readonly Color Surface       = Color.FromArgb(244, 246, 249);
        public static readonly Color Card          = Color.White;
        public static readonly Color TextDark      = Color.FromArgb(31, 41, 55);
        public static readonly Color TextLight     = Color.White;
        public static readonly Color GridLine      = Color.FromArgb(228, 232, 238);
        public static readonly Color AltRow        = Color.FromArgb(245, 247, 250);
        public static readonly Color FocusTint     = Color.FromArgb(235, 242, 251);

        public const string FontName = "Segoe UI";

        // ---- Entry point --------------------------------------------------------
        public static void Apply(Form form)
        {
            if (form == null) return;
            try
            {
                form.Font = new Font(FontName, form.Font.Size, form.Font.Style);

                // Only recolour the form surface when it has no custom background.
                if (form.BackgroundImage == null &&
                    (form.BackColor == SystemColors.Control || form.BackColor == SystemColors.Window))
                {
                    form.BackColor = Surface;
                }

                StyleTree(form);
                EnableEntranceAnimation(form);
                EnableResponsive(form);
            }
            catch { /* never let styling crash the app */ }
        }

        // ---- Recursive control styling -----------------------------------------
        private static void StyleTree(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                try { StyleOne(c); } catch { }
                if (c.HasChildren) StyleTree(c);
            }
        }

        private static void StyleOne(Control c)
        {
            if (c is Button btn)            { StyleButton(btn); }
            else if (c is TextBox tb)       { StyleTextBox(tb); }
            else if (c is DataGridView dgv) { StyleGrid(dgv); }
            else if (c is ComboBox cb)      { cb.FlatStyle = FlatStyle.Flat; cb.Font = new Font(FontName, cb.Font.Size); }
            else if (c is Panel pnl)
            {
                if (pnl.BackColor == SystemColors.Control && pnl.BackgroundImage == null)
                {
                    pnl.BackColor = Card;
                    AttachCardShadow(pnl);
                }
            }
        }

        // ---- Text boxes ---------------------------------------------------------
        public static void StyleTextBox(TextBox tb)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            Color original = tb.BackColor;
            tb.Enter += (s, e) => { try { tb.BackColor = FocusTint; } catch { } };
            tb.Leave += (s, e) => { try { tb.BackColor = original; } catch { } };
        }

        // ---- Buttons ------------------------------------------------------------
        public static void StyleButton(Button btn)
        {
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;

            bool isIconButton = btn.Image != null || btn.BackgroundImage != null;
            if (isIconButton)
            {
                // keep the icon/graphic look; just add a soft hover highlight
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, Primary);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(56, Primary);
                return;
            }

            // Semantic colour by purpose, inferred from the button's text/name, so
            // every page gets a consistent visual hierarchy:
            //   danger (exit/delete/logout/cancel/clear) -> AIUB red
            //   navigation (back)                         -> slate grey
            //   primary (everything else)                 -> AIUB navy
            string key = ((btn.Text ?? "") + " " + (btn.Name ?? "")).ToLowerInvariant();
            Color baseColor = Primary, hoverColor = PrimaryHover, downColor = PrimaryDark;

            if (key.Contains("exit") || key.Contains("delete") || key.Contains("remove") ||
                key.Contains("logout") || key.Contains("log out") || key.Contains("cancel") ||
                key.Contains("clear") || key.Contains("reject") || key.Contains("decline"))
            {
                baseColor = Accent; hoverColor = AccentHover; downColor = Color.FromArgb(120, 8, 28);
            }
            else if (key.Contains("back") || key.Contains("return") || key.Contains("previous"))
            {
                baseColor = Slate; hoverColor = SlateHover; downColor = Color.FromArgb(40, 50, 66);
            }

            btn.BackColor = baseColor;
            btn.ForeColor = TextLight;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = downColor;
            // Keep the button's original weight (forcing Bold widens the text and
            // can clip labels on tightly-sized buttons like "Create An Account").
            if (btn.Font != null)
                btn.Font = new Font(FontName, btn.Font.Size, btn.Font.Style);
            btn.AutoEllipsis = false;

            RoundButton(btn);
            btn.Resize -= RoundOnResize;
            btn.Resize += RoundOnResize;
        }

        private static void RoundOnResize(object sender, EventArgs e) => RoundButton(sender as Button);

        private static void RoundButton(Button btn)
        {
            if (btn == null || btn.Width <= 1 || btn.Height <= 1) return;
            int r = Math.Max(2, Math.Min(14, Math.Min(btn.Width, btn.Height) / 2));
            using (var path = new GraphicsPath())
            {
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(btn.Width - r - 1, 0, r, r, 270, 90);
                path.AddArc(btn.Width - r - 1, btn.Height - r - 1, r, r, 0, 90);
                path.AddArc(0, btn.Height - r - 1, r, r, 90, 90);
                path.CloseFigure();
                btn.Region = new Region(path);
            }
        }

        // ---- Soft card shadow ---------------------------------------------------
        private static readonly HashSet<Panel> _shadowed = new HashSet<Panel>();

        private static void AttachCardShadow(Panel pnl)
        {
            var parent = pnl.Parent;
            if (parent == null || _shadowed.Contains(pnl)) return;
            _shadowed.Add(pnl);
            parent.Paint += (s, e) =>
            {
                try
                {
                    if (pnl.IsDisposed || !pnl.Visible) return;
                    Rectangle r = pnl.Bounds;
                    for (int i = 5; i >= 1; i--)
                    {
                        int a = 6 + (5 - i) * 4; // softer further out
                        using (var b = new SolidBrush(Color.FromArgb(a, 20, 30, 50)))
                            e.Graphics.FillRectangle(b, r.X - i, r.Y + 2, r.Width + 2 * i, r.Height + i);
                    }
                }
                catch { }
            };
            try { parent.Invalidate(); } catch { }
        }

        // ---- Data grids ---------------------------------------------------------
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Card;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = GridLine;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.RowTemplate.Height = 32;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextLight;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(FontName, 10f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.DefaultCellStyle.Font = new Font(FontName, 9.75f);
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = PrimaryHover;
            dgv.DefaultCellStyle.SelectionForeColor = TextLight;
            dgv.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = AltRow;
        }

        // ---- Gradient helper (used by custom screens like the splash) -----------
        public static void PaintVerticalGradient(Graphics g, Rectangle rect, Color top, Color bottom)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            using (var brush = new LinearGradientBrush(rect, top, bottom, LinearGradientMode.Vertical))
                g.FillRectangle(brush, rect);
        }

        public static void RoundControl(Control c, int radius)
        {
            if (c == null || c.Width <= 1 || c.Height <= 1) return;
            int r = Math.Max(2, Math.Min(radius, Math.Min(c.Width, c.Height) / 2));
            using (var path = new GraphicsPath())
            {
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(c.Width - r - 1, 0, r, r, 270, 90);
                path.AddArc(c.Width - r - 1, c.Height - r - 1, r, r, 0, 90);
                path.AddArc(0, c.Height - r - 1, r, r, 90, 90);
                path.CloseFigure();
                c.Region = new Region(path);
            }
        }

        // ---- Fade + slide entrance animation ------------------------------------
        private static void EnableEntranceAnimation(Form form)
        {
            form.Opacity = 0d;
            form.Shown += (s, e) =>
            {
                bool canSlide = form.WindowState == FormWindowState.Normal;
                int targetTop = form.Top;
                if (canSlide) form.Top = targetTop + 26;

                var t = new Timer { Interval = 15 };
                t.Tick += (s2, e2) =>
                {
                    if (form.IsDisposed) { t.Stop(); t.Dispose(); return; }
                    bool done = true;

                    if (form.Opacity < 1d)
                    {
                        form.Opacity = Math.Min(1d, form.Opacity + 0.10d);
                        done = false;
                    }
                    if (canSlide && form.Top > targetTop)
                    {
                        int step = Math.Max(1, (form.Top - targetTop) / 2);
                        form.Top = Math.Max(targetTop, form.Top - step);
                        if (form.Top > targetTop) done = false;
                    }
                    if (done) { form.Opacity = 1d; t.Stop(); t.Dispose(); }
                };
                t.Start();
            };
        }

        // ---- Responsive proportional scaling ------------------------------------
        private sealed class OrigInfo
        {
            public Rectangle Bounds;
            public float FontSize;
        }

        private sealed class FormLayout
        {
            public Size BaseClient;
            public readonly Dictionary<Control, OrigInfo> Items = new Dictionary<Control, OrigInfo>();
        }

        private static readonly ConditionalWeakTable<Form, FormLayout> _layouts =
            new ConditionalWeakTable<Form, FormLayout>();

        private static void EnableResponsive(Form form)
        {
            form.Load += (s, e) =>
            {
                var layout = new FormLayout { BaseClient = form.ClientSize };
                Capture(form, layout);
                _layouts.Remove(form);
                _layouts.Add(form, layout);
            };

            form.Resize += (s, e) =>
            {
                if (!_layouts.TryGetValue(form, out var layout)) return;
                if (layout.BaseClient.Width <= 0 || layout.BaseClient.Height <= 0) return;

                float sx = form.ClientSize.Width / (float)layout.BaseClient.Width;
                float sy = form.ClientSize.Height / (float)layout.BaseClient.Height;
                if (sx <= 0 || sy <= 0) return;
                float fontScale = Math.Min(sx, sy);

                form.SuspendLayout();
                try
                {
                    foreach (var kv in layout.Items)
                    {
                        var ctl = kv.Key;
                        if (ctl == null || ctl.IsDisposed) continue;
                        var o = kv.Value;
                        ctl.Bounds = new Rectangle(
                            (int)Math.Round(o.Bounds.X * sx),
                            (int)Math.Round(o.Bounds.Y * sy),
                            (int)Math.Round(o.Bounds.Width * sx),
                            (int)Math.Round(o.Bounds.Height * sy));
                        if (ctl.Font != null && o.FontSize > 0)
                        {
                            float newSize = Math.Max(6f, o.FontSize * fontScale);
                            if (Math.Abs(newSize - ctl.Font.Size) > 0.2f)
                                ctl.Font = new Font(ctl.Font.FontFamily, newSize, ctl.Font.Style);
                        }
                    }
                }
                catch { }
                finally { form.ResumeLayout(); }
                try { form.Invalidate(true); } catch { }
            };
        }

        private static void Capture(Control parent, FormLayout layout)
        {
            foreach (Control c in parent.Controls)
            {
                if (!layout.Items.ContainsKey(c))
                {
                    layout.Items[c] = new OrigInfo
                    {
                        Bounds = c.Bounds,
                        FontSize = c.Font?.Size ?? 0f
                    };
                }
                if (c.HasChildren) Capture(c, layout);
            }
        }
    }
}
