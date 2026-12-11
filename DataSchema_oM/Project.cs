/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2024, the respective contributors. All rights reserved.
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
using System.Collections.Generic;

namespace BH.oM.DataSchema
{
    [Description("A Buro Happold project, identified by its job number. The project name is the inherited Name property.")]
    public class Project : BHoMObject
    {
        [DisplayText("Project number")]
        [Description("Buro Happold job number identifying the project. " +
                     "Not nullable. " +
                     "Derivation: Not read from the model. " +
                     "Aliases: job number, project code.")]
        public virtual string Number { get; set; } = "";

        [Description("Zero-padded numeric project code. Primary key of this table and of Project nodes in the Graph DB; join key to OpenAsset project_code and other project datasets. Example: 0044732.")]
        [DisplayText("Project Code")]
        public virtual string ProjectCode { get; set; } = "";

        [Description("Project display name. Example: Pitlochry Festival Theatre - Master.")]
        [DisplayText("Project Name")]
        public virtual string ProjectName { get; set; } = "";

        [Description("Full project name as held in SSAS, combining code and name. Example: 0044732 - Sandymoor South and Wharford Farm.")]
        [DisplayText("Project Name Long")]
        public virtual string ProjectNameLong { get; set; } = "";

        [Description("Lifecycle status of the project. Example: Active.")]
        [DisplayText("Project Status")]
        public virtual string ProjectStatus { get; set; } = "";

        [Description("Business unit responsible for the project. Example: UK+.")]
        [DisplayText("Project Business Unit")]
        public virtual string ProjectBusinessUnit { get; set; } = "";

        [Description("Calendar year the project started. Example: 2019.")]
        [DisplayText("Project Start Year")]
        public virtual int ProjectStartYear { get; set; } = 0;

        [Description("OpenAsset: short descriptive summary or abstract of the project, typically one or two sentences; frequently empty or null.")]
        [DisplayText("Project Description")]
        public virtual string ProjectDescription { get; set; } = "";

        [Description("OpenAsset: comma-separated list of the Buro Happold services and disciplines delivered on the project.")]
        [DisplayText("Project Services")]
        public virtual string ProjectServices { get; set; } = "";

        [Description("OpenAsset: deep link to the project overview page in OpenAsset.")]
        [DisplayText("Project OpenAsset URL")]
        public virtual string ProjectOpenassetUrl { get; set; } = "";

        [Description("Filing: every UNC / file path to the project filing folder(s) on the regional Buro Happold file servers (sorted); the server host indicates the office (e.g. srv-newyork07, srv-bath05). Empty when the project has no filing location.")]
        [DisplayText("Project Filing Locations")]
        public virtual List<string> ProjectFilingLocations { get; set; } = new List<string>();

        [Description("SHA-256 of all the attributes above. Graph: update the node when it differs from the stored value.")]
        [DisplayText("Row Hash")]
        public virtual string row_hash { get; set; } = "";

        [Description("When this materialized view was last refreshed.")]
        [DisplayText("Gold Refreshed At")]
        public virtual DateTime gold_refreshed_at { get; set; } = DateTime.MinValue;

        [Description("Long-form marketing narrative describing the project, its scope and Buro Happolds role; free text that can run to several paragraphs and may be null. Example: Buro Happold was appointed to manage the Environmental Impact Assessment (EIA) process and prepare the Environmental Statement (ES) for 101 Prince of Wales Drive. The development provides over 800 homes alongside commercial, financial and education spaces across 12 buildings.")]
        [DisplayText("Marketing Project Description")]
        public virtual string MarketingProjectDescription { get; set; } = "";

        [Description("IsRefurbished. Indicates whether the project is a refurbishment.")]
        [DisplayText("IsRefurbished")]
        public virtual bool IsRefurbished { get; set; } = false;
    }
}
