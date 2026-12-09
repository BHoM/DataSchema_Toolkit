/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2025, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *
 *
 * The BHoM is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3.0 of the License, or
 * (at your option) any later version.
 *
 * The BHoM is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU Lesser General Public License for more details.
 *
 * You should have received a copy of the GNU Lesser General Public License
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.
 */

using BH.oM.Base;
using BH.oM.Base.Attributes;
using System;
using System.ComponentModel;

namespace BH.oM.DataSchema.Relationships
{
    [Description("Relationship from a Project to the ProjectDiscipline delivering work on it, with the revenue recognised per financial year.")]
    public class Delivered_By : BHoMObject
    {
        /***************************************************/
        /**** Properties                                ****/
        /***************************************************/

        [Description("From node: Project (graph.node_Project.ProjectCode). Zero-padded numeric project code. Example: 0044732.")]
        [DisplayText("Project Code")]
        public virtual string ProjectCode { get; set; } = "";

        [Description("To node: ProjectDiscipline (graph.node_ProjectDiscipline.ProjectDisciplineName). Engineering or consulting discipline delivering the work. Example: Structures.")]
        [DisplayText("Project Discipline Name")]
        public virtual string ProjectDisciplineName { get; set; } = "";

        [Description("Financial year in which the revenue was recognised, labelled by the year the financial year ends; the current financial year is year-to-date. -1 means the financial year is unknown in SSAS. Example: 2025.")]
        [DisplayText("Financial Year")]
        public virtual int FinancialYear { get; set; } = 0;

        [Description("Actual revenue recognised for this project / discipline / financial year combination, in reporting currency. Example: 17722.17.")]
        [DisplayText("Actual Revenue")]
        public virtual double ActualRevenue { get; set; } = 0.0;

        [Description("When this materialized view was last refreshed.")]
        [DisplayText("Gold Refreshed At")]
        public virtual DateTime gold_refreshed_at { get; set; } = DateTime.MinValue;

        /***************************************************/
    }
}
