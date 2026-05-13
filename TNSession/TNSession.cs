// Copyright QUANTOWER LLC. © 2017-2023. All rights reserved.

using System;
using System.Drawing;
using System.Collections.Generic;
using TradingPlatform.BusinessLayer;

namespace TNFirstIndicator
{
    public class TNFirstIndicator : Indicator
    {
        #region Általános beállítások
        [InputParameter("Vonalak meghosszabbítása (óra)", 5, 1, 168, 1, 0)]
        public int extensionHours = 24;

        [InputParameter("Vonalvastagság", 6, 1, 10, 1, 0)]
        public int lineWidth = 1;

        [InputParameter("Hosszabbítás színe", 7)]
        public Color extensionColor = Color.Gray;

        [InputParameter("Hosszabbítás stílusa", 8)]
        public System.Drawing.Drawing2D.DashStyle extensionDashStyle = System.Drawing.Drawing2D.DashStyle.Dot;

        [InputParameter("Középvonal stílusa", 9)]
        public System.Drawing.Drawing2D.DashStyle middleLineDashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
        
        #endregion

        #region Ázsia session paraméterek
        [InputParameter("Ázsia kezdő óra", 10, 0, 23, 1, 0)]
        public int asiaStartHour = 1;
        [InputParameter("Ázsia kezdő perc", 20, 0, 59, 1, 0)]
        public int asiaStartMinute = 0;
        [InputParameter("Ázsia vége óra", 30, 0, 23, 1, 0)]
        public int asiaEndHour = 4;
        [InputParameter("Ázsia vége perc", 40, 0, 59, 1, 0)]
        public int asiaEndMinute = 0;
        [InputParameter("Ázsia rectangle szín", 50)]
        public Color asiaRectangleColor = Color.FromArgb(50, Color.Blue);
        [InputParameter("Ázsia középvonal", 60)]
        public bool asiaShowMiddleLine = true;
        [InputParameter("Ázsia historikus rajzolása", 65)]
        public bool asiaShowHistorical = true;
        [InputParameter("Ázsia vonalak meghosszabbítása", 70)]
        public bool asiaExtendLines = true;
        #endregion

        #region London session paraméterek
        [InputParameter("London kezdő óra", 80, 0, 23, 1, 0)]
        public int londonStartHour = 7;
        [InputParameter("London kezdő perc", 90, 0, 59, 1, 0)]
        public int londonStartMinute = 0;
        [InputParameter("London vége óra", 100, 0, 23, 1, 0)]
        public int londonEndHour = 10;
        [InputParameter("London vége perc", 110, 0, 59, 1, 0)]
        public int londonEndMinute = 0;
        [InputParameter("London rectangle szín", 120)]
        public Color londonRectangleColor = Color.FromArgb(50, Color.Green);
        [InputParameter("London középvonal", 130)]
        public bool londonShowMiddleLine = true;
        [InputParameter("London historikus rajzolása", 135)]
        public bool londonShowHistorical = true;
        [InputParameter("London vonalak meghosszabbítása", 140)]
        public bool londonExtendLines = false;
        #endregion

        #region NY session paraméterek
        [InputParameter("NY kezdő óra", 150, 0, 23, 1, 0)]
        public int nyStartHour = 13;
        [InputParameter("NY kezdő perc", 160, 0, 59, 1, 0)]
        public int nyStartMinute = 0;
        [InputParameter("NY vége óra", 170, 0, 23, 1, 0)]
        public int nyEndHour = 16;
        [InputParameter("NY vége perc", 180, 0, 59, 1, 0)]
        public int nyEndMinute = 0;
        [InputParameter("NY rectangle szín", 190)]
        public Color nyRectangleColor = Color.FromArgb(50, Color.Red);
        [InputParameter("NY középvonal", 200)]
        public bool nyShowMiddleLine = true;
        [InputParameter("NY historikus rajzolása", 205)]
        public bool nyShowHistorical = true;
        [InputParameter("NY vonalak meghosszabbítása", 210)]
        public bool nyExtendLines = true;
        #endregion

        private class SessionData
        {
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public double High { get; set; }
            public double Low { get; set; }
            public bool IsActive { get; set; }
            public string Name { get; set; }
        }

        private SessionData currentAsiaSession;
        private SessionData currentLondonSession;
        private SessionData currentNYSession;

        private List<SessionData> asiaSessions = new List<SessionData>();
        private List<SessionData> londonSessions = new List<SessionData>();
        private List<SessionData> nySessions = new List<SessionData>();

        public TNFirstIndicator() : base()
        {
            Name = "Session Indicator - Fixed Extension";
            SeparateWindow = false;
        }

        protected override void OnInit()
        {
            currentAsiaSession = new SessionData { Name = "Asia", IsActive = false };
            currentLondonSession = new SessionData { Name = "London", IsActive = false };
            currentNYSession = new SessionData { Name = "NY", IsActive = false };

            asiaSessions.Clear();
            londonSessions.Clear();
            nySessions.Clear();
        }

        protected override void OnUpdate(UpdateArgs args)
        {
            if (Count < 1) return;

            DateTime currentTime = Time();
            double currentHigh = High();
            double currentLow = Low();

            ProcessSession(currentAsiaSession, asiaSessions, currentTime, currentHigh, currentLow, asiaStartHour, asiaStartMinute, asiaEndHour, asiaEndMinute);
            ProcessSession(currentLondonSession, londonSessions, currentTime, currentHigh, currentLow, londonStartHour, londonStartMinute, londonEndHour, londonEndMinute);
            ProcessSession(currentNYSession, nySessions, currentTime, currentHigh, currentLow, nyStartHour, nyStartMinute, nyEndHour, nyEndMinute);
        }

        private void ProcessSession(SessionData session, List<SessionData> sessionList, DateTime currentTime, double high, double low, int startH, int startM, int endH, int endM)
        {
            TimeSpan currentTimeOfDay = currentTime.TimeOfDay;
            TimeSpan sessionStart = new TimeSpan(startH, startM, 0);
            TimeSpan sessionEnd = new TimeSpan(endH, endM, 0);

            bool isInSession = IsTimeInSession(currentTimeOfDay, sessionStart, sessionEnd);

            if (isInSession && !session.IsActive)
            {
                session.IsActive = true;
                session.StartTime = currentTime;
                session.High = high;
                session.Low = low;
            }
            else if (isInSession && session.IsActive)
            {
                if (high > session.High) session.High = high;
                if (low < session.Low) session.Low = low;
            }
            else if (!isInSession && session.IsActive)
            {
                session.EndTime = currentTime;
                session.IsActive = false;
                sessionList.Add(new SessionData { StartTime = session.StartTime, EndTime = session.EndTime, High = session.High, Low = session.Low, Name = session.Name });
                if (sessionList.Count > 50) sessionList.RemoveAt(0);
            }
        }

        private bool IsTimeInSession(TimeSpan currentTime, TimeSpan start, TimeSpan end)
        {
            if (start <= end) return currentTime >= start && currentTime <= end;
            else return currentTime >= start || currentTime <= end;
        }

        public override void OnPaintChart(PaintChartEventArgs args)
        {
            Graphics gr = args.Graphics;
            var rect = args.Rectangle;

            DrawSessionGroup(gr, rect, asiaSessions, currentAsiaSession, asiaRectangleColor, asiaShowMiddleLine, asiaExtendLines, asiaShowHistorical);
            DrawSessionGroup(gr, rect, londonSessions, currentLondonSession, londonRectangleColor, londonShowMiddleLine, londonExtendLines, londonShowHistorical);
            DrawSessionGroup(gr, rect, nySessions, currentNYSession, nyRectangleColor, nyShowMiddleLine, nyExtendLines, nyShowHistorical);
        }

        private void DrawSessionGroup(Graphics gr, Rectangle rect, List<SessionData> sessions, SessionData active, Color color, bool showMid, bool extend, bool showHist)
        {
            if (showHist)
            {
                foreach (var s in sessions) DrawSession(gr, rect, s, color, showMid, extend);
            }
            else if (sessions.Count > 0)
            {
                DrawSession(gr, rect, sessions[sessions.Count - 1], color, showMid, extend);
            }

            if (active.IsActive && active.High > 0)
            {
                var temp = new SessionData { StartTime = active.StartTime, EndTime = Time(), High = active.High, Low = active.Low };
                DrawSession(gr, rect, temp, color, showMid, extend);
            }
        }

        private void DrawSession(Graphics gr, Rectangle rect, SessionData session, Color color, bool showMid, bool extend)
        {
            try
            {
                var converter = this.CurrentChart.MainWindow.CoordinatesConverter;
                float x1 = (float)converter.GetChartX(session.StartTime);
                float x2 = (float)converter.GetChartX(session.EndTime);
                float yHigh = (float)converter.GetChartY(session.High);
                float yLow = (float)converter.GetChartY(session.Low);

                // 1. Box és keret (az eredeti session színeivel)
                using (SolidBrush brush = new SolidBrush(color))
                    gr.FillRectangle(brush, x1, yHigh, x2 - x1, yLow - yHigh);

                using (Pen pen = new Pen(Color.FromArgb(color.A * 2, color.R, color.G, color.B), lineWidth))
                    gr.DrawRectangle(pen, x1, yHigh, x2 - x1, yLow - yHigh);

                // Kiterjesztés végpontja
                DateTime extensionEndTime = session.EndTime.AddHours(extensionHours);
                float xExtend = (float)converter.GetChartX(extensionEndTime);

                // 2. Középvonal rajzolása
                if (showMid)
                {
                    float yMid = (float)converter.GetChartY((session.High + session.Low) / 2.0);

                    // Ha a vonal meg van hosszabbítva, a hosszabbítás színét használjuk a kiterjesztett szakaszon
                    using (Pen midPen = new Pen(color, lineWidth))
                    {
                        midPen.DashStyle = middleLineDashStyle;
                        gr.DrawLine(midPen, x1, yMid, x2, yMid); // Session belüli szakasz
                    }

                    if (extend)
                    {
                        using (Pen extMidPen = new Pen(extensionColor, lineWidth))
                        {
                            extMidPen.DashStyle = extensionDashStyle;
                            gr.DrawLine(extMidPen, x2, yMid, xExtend, yMid); // Meghosszabbított szakasz
                        }
                    }
                }

                // 3. High és Low szélek meghosszabbítása
                if (extend)
                {
                    using (Pen extPen = new Pen(extensionColor, lineWidth))
                    {
                        extPen.DashStyle = extensionDashStyle;

                        // High vonal hosszabbítás
                        gr.DrawLine(extPen, x2, yHigh, xExtend, yHigh);

                        // Low vonal hosszabbítás
                        gr.DrawLine(extPen, x2, yLow, xExtend, yLow);
                    }
                }
            }
            catch { }
        }
    }
}