using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WeifenLuo.WinFormsUI.Docking
{
    public static class DockHelper
    {
        public static bool IsDockStateAutoHide(DockState dockState)
        {
            if (dockState == DockState.DockLeftAutoHide ||
                dockState == DockState.DockRightAutoHide ||
                dockState == DockState.DockTopAutoHide ||
                dockState == DockState.DockBottomAutoHide)
                return true;
            else
                return false;
        }

        public static bool IsDockStateValid(DockState dockState, DockAreas dockableAreas)
        {
            if (((dockableAreas & DockAreas.Float) == 0) &&
                (dockState == DockState.Float))
                return false;
            else if (((dockableAreas & DockAreas.Document) == 0) &&
                (dockState == DockState.Document))
                return false;
            else if (((dockableAreas & DockAreas.DockLeft) == 0) &&
                (dockState == DockState.DockLeft || dockState == DockState.DockLeftAutoHide))
                return false;
            else if (((dockableAreas & DockAreas.DockRight) == 0) &&
                (dockState == DockState.DockRight || dockState == DockState.DockRightAutoHide))
                return false;
            else if (((dockableAreas & DockAreas.DockTop) == 0) &&
                (dockState == DockState.DockTop || dockState == DockState.DockTopAutoHide))
                return false;
            else if (((dockableAreas & DockAreas.DockBottom) == 0) &&
                (dockState == DockState.DockBottom || dockState == DockState.DockBottomAutoHide))
                return false;
            else
                return true;
        }

        public static bool IsDockWindowState(DockState state)
        {
            if (state == DockState.DockTop || state == DockState.DockBottom || state == DockState.DockLeft ||
                state == DockState.DockRight || state == DockState.Document)
                return true;
            else
                return false;
        }

        public static DockState ToggleAutoHideState(DockState state)
        {
            if (state == DockState.DockLeft)
                return DockState.DockLeftAutoHide;
            else if (state == DockState.DockRight)
                return DockState.DockRightAutoHide;
            else if (state == DockState.DockTop)
                return DockState.DockTopAutoHide;
            else if (state == DockState.DockBottom)
                return DockState.DockBottomAutoHide;
            else if (state == DockState.DockLeftAutoHide)
                return DockState.DockLeft;
            else if (state == DockState.DockRightAutoHide)
                return DockState.DockRight;
            else if (state == DockState.DockTopAutoHide)
                return DockState.DockTop;
            else if (state == DockState.DockBottomAutoHide)
                return DockState.DockBottom;
            else
                return state;
        }

        public static DockPane PaneAtPoint(Point pt, DockPanel dockPanel)
        {
            if (!Win32Helper.IsRunningOnMono)
                for (Control control = Win32Helper.ControlAtPoint(pt); control != null; control = control.Parent)
                {
                    IDockContent content = control as IDockContent;
                    if (content != null && content.DockHandler.DockPanel == dockPanel)
                        return content.DockHandler.Pane;

                    DockPane pane = control as DockPane;
                    if (pane != null && pane.DockPanel == dockPanel)
                        return pane;
                }

            return null;
        }

        public static FloatWindow FloatWindowAtPoint(Point pt, DockPanel dockPanel)
        {
            if (!Win32Helper.IsRunningOnMono)
                for (Control control = Win32Helper.ControlAtPoint(pt); control != null; control = control.Parent)
                {
                    FloatWindow floatWindow = control as FloatWindow;
                    if (floatWindow != null && floatWindow.DockPanel == dockPanel)
                        return floatWindow;
                }

            return null;
        }

        /// <summary>
        /// Hiển thị DockContent dưới dạng floating và căn giữa.
        /// </summary>
        /// <param name="content">DockContent cần hiển thị</param>
        /// <param name="dockPanel">DockPanel chính</param>
        /// <param name="mainForm">Form chính (MDI)</param>
        /// <param name="centerTo">Chọn căn giữa theo MainForm, DockPanel, Screen, CurrentScreen</param>
        public static void ShowCentered(DockContent content, DockPanel dockPanel, Form mainForm, CenterTo centerTo, Size? size = null)
        {
            // Show floating
            content.Show(dockPanel, DockState.Float);

            var floatWin = content.FloatPane.FloatWindow;

            // Lấy kích thước mong muốn từ thiết kế
            Size childSize = content.Size;
            if (childSize.Width < 200 || childSize.Height < 100)
                childSize = new Size(mainForm.Width / 2, mainForm.Height / 2);

            // Xác định vùng tham chiếu để căn giữa
            Rectangle parentBounds;
            switch (centerTo)
            {
                case CenterTo.MainForm:
                    parentBounds = mainForm.Bounds;
                    break;

                case CenterTo.DockPanel:
                    parentBounds = dockPanel.Bounds;
                    // DockPanel.Bounds là toạ độ relative → convert ra screen
                    parentBounds = mainForm.RectangleToScreen(parentBounds);
                    break;

                case CenterTo.Screen:
                    parentBounds = Screen.PrimaryScreen.WorkingArea;
                    break;

                case CenterTo.CurrentScreen:
                    parentBounds = Screen.FromControl(mainForm).WorkingArea;
                    break;

                default:
                    parentBounds = mainForm.Bounds;
                    break;
            }

            // Tính vị trí giữa
            int x = parentBounds.Left + (parentBounds.Width - childSize.Width) / 2;
            int y = parentBounds.Top + (parentBounds.Height - childSize.Height) / 2;

            // ép FloatWindow = đúng kích thước form thiết kế
            floatWin.Size = childSize;
            floatWin.Location = new Point(x, y);
        }
        // Căn giữa theo DockPanel
        // DockHelper.ShowCentered(logViewer, dockPanel, this, CenterTo.DockPanel);
        // Hoặc căn giữa theo MainForm (this)
        // DockHelper.ShowCentered(orders, dockPanel, this, CenterTo.MainForm);

        public static void ArrangeFloatingWindows(string mode, DockPanel dockPanel, Form mainForm)
        {
            // Lấy tất cả DockContent đang ở trạng thái Float
            List<DockContent> floatWindows = GetDockContents(dockPanel);

            if (floatWindows == null || !floatWindows.Any()) return;

            Rectangle formBounds = mainForm.Bounds;

            if (mode == "tile")
            {
                int count = floatWindows.Count;
                int cols = (int)Math.Ceiling(Math.Sqrt(count));
                int rows = (int)Math.Ceiling((double)count / cols);

                int cellWidth = formBounds.Width / cols;
                int cellHeight = formBounds.Height / rows;

                for (int i = 0; i < count; i++)
                {
                    int row = i / cols;
                    int col = i % cols;
                    var rect = new Rectangle(
                        formBounds.Left + col * cellWidth + 20,
                        formBounds.Top + row * cellHeight + 40,
                        cellWidth - 40,
                        cellHeight - 60
                    );
                    floatWindows[i].FloatPane.FloatWindow.Bounds = rect;
                }
            }
            else if (mode == "cascade")
            {
                int offsetX = 40;
                int offsetY = 30;
                int baseWidth = (int)(formBounds.Width * 0.7);
                int baseHeight = (int)(formBounds.Height * 0.7);

                for (int i = 0; i < floatWindows.Count; i++)
                {
                    var rect = new Rectangle(
                        formBounds.Left + 50 + i * offsetX,
                        formBounds.Top + 50 + i * offsetY,
                        baseWidth,
                        baseHeight
                    );
                    floatWindows[i].FloatPane.FloatWindow.Bounds = rect;
                }
            }
        }

        private static List<DockContent> GetDockContents(DockPanel dockPanel)
        {
            return dockPanel.Contents
                            .OfType<DockContent>()
                            .Where(c => c.DockState == DockState.Float)
                            .ToList();
        }

        public static void CloseAllDockFloat(DockPanel dockPanel)
        {
            var floatWindows = GetDockContents(dockPanel);

            if (floatWindows != null && floatWindows.Any())
            {
                // Đóng tất cả DockContent đang Float
                foreach (var content in floatWindows)
                {
                    if (content.DockState == DockState.Float && !content.IsDisposed)
                    {
                        content.Close();
                    }
                }
            }

            // 3. Đóng hết FloatWindow (nếu còn sót)
            if (dockPanel.FloatWindows.Any())
            {
                foreach (var floatWindow in dockPanel.FloatWindows.ToList())
                {
                    if (!floatWindow.IsDisposed)
                        floatWindow.Close();
                }
            }
        }

        /// <summary>
        /// Tìm ToolWindow (DockContent) theo kiểu T trong DockPanel.
        /// </summary>
        public static T? FindToolWindow<T>(DockPanel dockPanel) where T : DockContent
        {
            return dockPanel.Contents.OfType<T>().FirstOrDefault(f =>
                f.DockState != DockState.Document &&
                f.DockState != DockState.Hidden);
        }

        /// <summary>
        /// Tìm Document (DockContent) theo kiểu T trong DockPanel.
        /// </summary>
        public static T? FindDocument<T>(DockPanel dockPanel) where T : DockContent
        {
            return dockPanel.Contents.OfType<T>().FirstOrDefault(f =>
                f.DockState == DockState.Document);
        }

        /// <summary>
        /// Kiểm tra DockContent có đang là ToolWindow không.
        /// </summary>
        public static bool IsToolWindow(DockContent content)
        {
            return content.DockState != DockState.Document && content.DockState != DockState.Hidden;
        }

        /// <summary>
        /// Kiểm tra DockContent có đang là Document không.
        /// </summary>
        public static bool IsDocument(DockContent content)
        {
            return content.DockState == DockState.Document;
        }

        /// <summary>
        /// Ẩn hoặc hiện ToolWindow (toggle).
        /// </summary>
        public static void ToggleToolWindow<T>(DockPanel dockPanel, DockState dockState = DockState.DockRight) where T : DockContent, new()
        {
            var win = FindToolWindow<T>(dockPanel);

            if (win == null)
            {
                // Chưa có, tạo mới
                win = new T();
                win.Show(dockPanel, dockState);
            }
            else
            {
                // Có rồi -> toggle ẩn/hiện
                if (win.DockState == DockState.Hidden)
                    win.Show(dockPanel, dockState);
                else
                    win.Hide();
            }
        }

        /// <summary>
        /// Kích hoạt hoặc mở Document (nếu chưa mở).
        /// </summary>
        public static T ShowOrActivate<T>(DockPanel dockPanel, DockState state = DockState.Document) where T : DockContent, new()
        {
            var doc = dockPanel.Contents.OfType<T>().FirstOrDefault();
            if (doc == null)
            {
                doc = new T();
                doc.Show(dockPanel, state);
            }
            else
            {
                doc.Activate();
            }

            return doc;
        }

        /// <summary>
        /// Đóng tất cả ToolWindows.
        /// </summary>
        public static void CloseAllToolWindows(DockPanel dockPanel)
        {
            foreach (var tool in dockPanel.Contents.OfType<DockContent>().Where(IsToolWindow))
            {
                tool.Hide();
            }
        }

        /// <summary>
        /// In ra danh sách các DockContent hiện có.
        /// </summary>
        public static void PrintAll(DockPanel dockPanel)
        {
            foreach (var form in dockPanel.Contents.OfType<DockContent>())
            {
                Console.WriteLine($"{form.Text} - {form.DockState}");
            }
        }

        public static bool IsDockStateDocked(DockState dockState)
        {
            return (dockState == DockState.DockLeft ||
                dockState == DockState.DockRight ||
                dockState == DockState.DockTop ||
                dockState == DockState.DockBottom);
        }

        public static bool IsDockBottom(DockState dockState)
        {
            return (dockState == DockState.DockBottom || dockState == DockState.DockBottomAutoHide) ? true : false;
        }

        public static bool IsDockLeft(DockState dockState)
        {
            return (dockState == DockState.DockLeft || dockState == DockState.DockLeftAutoHide) ? true : false;
        }

        public static bool IsDockRight(DockState dockState)
        {
            return (dockState == DockState.DockRight || dockState == DockState.DockRightAutoHide) ? true : false;
        }

        public static bool IsDockTop(DockState dockState)
        {
            return (dockState == DockState.DockTop || dockState == DockState.DockTopAutoHide) ? true : false;
        }

        public static bool IsValidRestoreState(DockState state)
        {
            if (state == DockState.DockLeft || state == DockState.DockRight || state == DockState.DockTop ||
                state == DockState.DockBottom || state == DockState.Document)
                return true;
            else
                return false;
        }

    }
}
