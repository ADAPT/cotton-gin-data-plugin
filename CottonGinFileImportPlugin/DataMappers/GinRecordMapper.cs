using AgGateway.ADAPT.ApplicationDataModel.ADM;
using AgGateway.ADAPT.ApplicationDataModel.Common;
using AgGateway.ADAPT.ApplicationDataModel.Logistics;
using AgGateway.ADAPT.ApplicationDataModel.Products;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using AgGateway.ADAPT.ApplicationDataModel.Documents;

namespace CottonGinFileImportPlugin.DataMappers
{
    public class GinRecordMapper
    {
        public static AgGateway.ADAPT.ApplicationDataModel.Documents.ObsCollection MapGinRecordObsCollection(PublisherDataModel.GinRecord ginRecord, List<AgGateway.ADAPT.ApplicationDataModel.Documents.Obs> _obs, int obsCollectionID, AgGateway.ADAPT.ApplicationDataModel.Documents.ObsCollection obsCollection, ObsDataset obsDataset, ApplicationDataModel adm)
        {
            //Create the phenomenon information
            string GMTDate = ginRecord.GinDate;
            string GMTTime = ginRecord.GinLocalTime;
            DateTime dt = DateTime.Parse(GMTDate + " " + GMTTime);
            TimeScope phenTime = new TimeScope();
            phenTime.DateContext = DateContextEnum.PhenomenonTime;
            phenTime.TimeStamp1 = dt;
            obsCollection.TimeScopes.Add(phenTime);

            //We don't have spacial extent information at the Gin
            //Do we want to input the geolocation of the gin??
            //AgGateway.ADAPT.ApplicationDataModel.Shapes.Point point = new AgGateway.ADAPT.ApplicationDataModel.Shapes.Point();
            //point.X = Convert.ToDouble(ginRecord.Lon);
            //point.Y = Convert.ToDouble(ginRecord.Lat);
            //obsCollection.SpatialExtent = point;

            //First associate the grower with the ObservationCollection
            bool containsGrower = false;
            Grower grower = null;
            foreach (Grower currentGrower in adm.Catalog.Growers)
            {
                if (ginRecord.Grower != null)
                {
                    if (currentGrower.Name.Trim() == ginRecord.Grower.Trim())
                    {
                        containsGrower = true;
                        grower = currentGrower;
                        break;
                    }
                }
            }

            if (containsGrower)
            {
                int? growerID = grower.Id.ReferenceId;
                growerID = growerID ?? default(int);
                obsCollection.GrowerId = growerID;
            }

            Obs loadWeight = new Obs();
            loadWeight.TimeScopes.Add(phenTime);
            loadWeight.OMCode = "G_LOAD_WT_NA_C";
            loadWeight.Value = ginRecord.LoadWeight;
            loadWeight.UoMCode = "lbs";
            obsCollection.ObsIds.Add(loadWeight.Id.ReferenceId);
            _obs.Add(loadWeight);

            Obs moduleWeight = new Obs();
            moduleWeight.TimeScopes.Add(phenTime);
            moduleWeight.OMCode = "G_MODULE_WT_NA";
            moduleWeight.Value = ginRecord.ModuleWeight;
            moduleWeight.UoMCode = "lbs";
            obsCollection.ObsIds.Add(moduleWeight.Id.ReferenceId);
            _obs.Add(moduleWeight);

            Obs moduleWeightPredicted = new Obs();
            moduleWeightPredicted.TimeScopes.Add(phenTime);
            moduleWeightPredicted.OMCode = "G_MODULE_WT_NA_P";
            moduleWeightPredicted.Value = ginRecord.ModuleWeightPredicted;
            moduleWeightPredicted.UoMCode = "lbs";
            obsCollection.ObsIds.Add(moduleWeightPredicted.Id.ReferenceId);
            _obs.Add(moduleWeightPredicted);

            Obs loadFiberWeightPredicted = new Obs();
            loadFiberWeightPredicted.TimeScopes.Add(phenTime);
            loadFiberWeightPredicted.OMCode = "G_LOAD_FIBERWT_NA_P";
            loadFiberWeightPredicted.Value = ginRecord.LoadFiberWeightPredicted;
            loadFiberWeightPredicted.UoMCode = "lbs";
            obsCollection.ObsIds.Add(loadFiberWeightPredicted.Id.ReferenceId);
            _obs.Add(loadFiberWeightPredicted);

            Obs moduleFiberWeightPredicted = new Obs();
            moduleFiberWeightPredicted.TimeScopes.Add(phenTime);
            moduleFiberWeightPredicted.OMCode = "G_MODULE_FIBERWT_NA_P";
            moduleFiberWeightPredicted.Value = ginRecord.ModuleFiberWeightPredicted;
            moduleFiberWeightPredicted.UoMCode = "lbs";
            obsCollection.ObsIds.Add(moduleFiberWeightPredicted.Id.ReferenceId);
            _obs.Add(moduleFiberWeightPredicted);

            Obs loadFiberPercent = new Obs();
            loadFiberPercent.TimeScopes.Add(phenTime);
            loadFiberPercent.OMCode = "G_LOAD_FIBERPERCENT_NA_C";
            loadFiberPercent.Value = ginRecord.LoadFiberPercent;
            loadFiberPercent.UoMCode = "pct";
            obsCollection.ObsIds.Add(loadFiberPercent.Id.ReferenceId);
            _obs.Add(loadFiberPercent);

            Obs loadFiberPercentPredicted = new Obs();
            loadFiberPercentPredicted.TimeScopes.Add(phenTime);
            loadFiberPercentPredicted.OMCode = "G_LOAD_FIBERPERCENT_NA_P";
            loadFiberPercentPredicted.Value = ginRecord.LoadFiberPercentPredicted;
            loadFiberPercentPredicted.UoMCode = "pct";
            obsCollection.ObsIds.Add(loadFiberPercentPredicted.Id.ReferenceId);
            _obs.Add(loadFiberPercentPredicted);

            Obs moduleFiberPercent = new Obs();
            moduleFiberPercent.TimeScopes.Add(phenTime);
            moduleFiberPercent.OMCode = "G_MODULE_FIBERPERCENT_NA_C";
            moduleFiberPercent.Value = ginRecord.ModuleFiberPercent;
            moduleFiberPercent.UoMCode = "pct";
            obsCollection.ObsIds.Add(moduleFiberPercent.Id.ReferenceId);
            _obs.Add(moduleFiberPercent);

            Obs moduleFiberPercentPredicted = new Obs();
            moduleFiberPercentPredicted.TimeScopes.Add(phenTime);
            moduleFiberPercentPredicted.OMCode = "G_MODULE_FIBERPERCENT_NA_P";
            moduleFiberPercentPredicted.Value = ginRecord.ModuleFiberPercentPredicted;
            moduleFiberPercentPredicted.UoMCode = "pct";
            obsCollection.ObsIds.Add(moduleFiberPercentPredicted.Id.ReferenceId);
            _obs.Add(moduleFiberPercentPredicted);

            ObsCodeComponent client = new ObsCodeComponent();
            client.ComponentCode = "G_GROWER_NAME_NA";
            client.ComponentType = "PARAMETER";
            client.Selector = "GROWER_NAME";
            client.Description = "Client who’s field is being harvested.";
            client.Value = ginRecord.Grower;
            client.ValueType = OMCodeComponentValueTypeEnum.String;
            client.ValueUoMCode = "";
            obsCollection.CodeComponents.Add(client);

            ObsCodeComponent farm = new ObsCodeComponent();
            farm.ComponentCode = "G_FARM_NAME_NA";
            farm.ComponentType = "FEATURE_OF_INTEREST";
            farm.Selector = "FARM_NAME";
            farm.Description = "Farm being harvested.";
            farm.Value = ginRecord.Farm;
            farm.ValueType = OMCodeComponentValueTypeEnum.String;
            farm.ValueUoMCode = "";
            obsCollection.CodeComponents.Add(farm);

            ObsCodeComponent field = new ObsCodeComponent();
            field.ComponentCode = "G_FIELD_NAME_NA";
            field.ComponentType = "FEATURE_OF_INTEREST";
            field.Selector = "FIELD_NAME";
            field.Description = "Field being harvested.";
            field.Value = ginRecord.Field;
            field.ValueType = OMCodeComponentValueTypeEnum.String;
            field.ValueUoMCode = "";
            obsCollection.CodeComponents.Add(field);

            ObsCodeComponent cropCultivar = new ObsCodeComponent();
            cropCultivar.ComponentCode = "G_CULTIVAR_NAME_NA";
            cropCultivar.ComponentType = "FEATURE_OF_INTEREST";
            cropCultivar.Selector = "CROP_VARIETY_NAME";
            cropCultivar.Description = "The variety of cotton crop being harvested.";
            cropCultivar.Value = ginRecord.CropCultivar;
            cropCultivar.ValueType = OMCodeComponentValueTypeEnum.String;
            cropCultivar.ValueUoMCode = "";
            obsCollection.CodeComponents.Add(cropCultivar);

            Obs ginCode = new Obs();
            ginCode.TimeScopes.Add(phenTime);
            ginCode.OMCode = "G_PBI_CLSOFFGIN_NA";
            ginCode.Value = ginRecord.GinCode;
            ginCode.UoMCode = "";
            obsCollection.ObsIds.Add(ginCode.Id.ReferenceId);
            _obs.Add(ginCode);

            Obs ginSerial = new Obs();
            ginSerial.TimeScopes.Add(phenTime);
            ginSerial.OMCode = "G_PBI_GINSERIAL_NA";
            ginSerial.Value = ginRecord.GinSerial;
            ginSerial.UoMCode = "";
            obsCollection.ObsIds.Add(ginSerial.Id.ReferenceId);
            _obs.Add(ginSerial);

            Obs ginBaleProcessTime = new Obs();
            ginBaleProcessTime.TimeScopes.Add(phenTime);
            ginBaleProcessTime.OMCode = "G_BALE_PROCESS_TIME_C";
            ginBaleProcessTime.Value = ginRecord.GinBaleProcessTime;
            ginBaleProcessTime.UoMCode = "hrs:min:sec";
            obsCollection.ObsIds.Add(ginBaleProcessTime.Id.ReferenceId);
            _obs.Add(ginBaleProcessTime);

            Obs ginBaleProcessTimeSecondsPredicted = new Obs();
            ginBaleProcessTimeSecondsPredicted.TimeScopes.Add(phenTime);
            ginBaleProcessTimeSecondsPredicted.OMCode = "G_BALETIME_SECX_PR";
            ginBaleProcessTimeSecondsPredicted.Value = ginRecord.GinBaleProcessTimeSecondsPredicted;
            ginBaleProcessTimeSecondsPredicted.UoMCode = "sec";
            obsCollection.ObsIds.Add(ginBaleProcessTimeSecondsPredicted.Id.ReferenceId);
            _obs.Add(ginBaleProcessTimeSecondsPredicted);

            Obs ginBaleProcessTimeSeconds = new Obs();
            ginBaleProcessTimeSeconds.TimeScopes.Add(phenTime);
            ginBaleProcessTimeSeconds.OMCode = "G_BALETIME_SECY_BH";
            ginBaleProcessTimeSeconds.Value = ginRecord.GinBaleProcessTimeSeconds;
            ginBaleProcessTimeSeconds.UoMCode = "sec";
            obsCollection.ObsIds.Add(ginBaleProcessTimeSeconds.Id.ReferenceId);
            _obs.Add(ginBaleProcessTimeSeconds);

            Obs ginBalesPerHourPredicted = new Obs();
            ginBalesPerHourPredicted.TimeScopes.Add(phenTime);
            ginBalesPerHourPredicted.OMCode = "G_BALE_AVGRATEX_PR_C";
            ginBalesPerHourPredicted.Value = ginRecord.GinBalesPerHourPredicted;
            ginBalesPerHourPredicted.UoMCode = "hrs";
            obsCollection.ObsIds.Add(ginBalesPerHourPredicted.Id.ReferenceId);
            _obs.Add(ginBalesPerHourPredicted);

            Obs ginBalesPerHour = new Obs();
            ginBalesPerHour.TimeScopes.Add(phenTime);
            ginBalesPerHour.OMCode = "G_BALE_AVGRATEY_BH_C";
            ginBalesPerHour.Value = ginRecord.GinBalesPerHour;
            ginBalesPerHour.UoMCode = "hrs";
            obsCollection.ObsIds.Add(ginBalesPerHour.Id.ReferenceId);
            _obs.Add(ginBalesPerHour);

            Obs moistureContentFeeder = new Obs();
            moistureContentFeeder.TimeScopes.Add(phenTime);
            moistureContentFeeder.OMCode = "G_SEEDCOT_MC_MF";
            moistureContentFeeder.Value = ginRecord.MoistureContentFeeder;
            moistureContentFeeder.UoMCode = "pct";
            obsCollection.ObsIds.Add(moistureContentFeeder.Id.ReferenceId);
            _obs.Add(moistureContentFeeder);

            Obs moistureContentPregs = new Obs();
            moistureContentPregs.TimeScopes.Add(phenTime);
            moistureContentPregs.OMCode = "G_SEEDCOT_MC_PREGS";
            moistureContentPregs.Value = ginRecord.MoistureContentPregs;
            moistureContentPregs.UoMCode = "pct";
            obsCollection.ObsIds.Add(moistureContentPregs.Id.ReferenceId);
            _obs.Add(moistureContentPregs);

            Obs baleWeightGross = new Obs();
            baleWeightGross.TimeScopes.Add(phenTime);
            baleWeightGross.OMCode = "G_BALE_GROSSWT_BH";
            baleWeightGross.Value = ginRecord.BaleWeightGross;
            baleWeightGross.UoMCode = "lbs";
            obsCollection.ObsIds.Add(baleWeightGross.Id.ReferenceId);
            _obs.Add(baleWeightGross);

            Obs baleWeightNet = new Obs();
            baleWeightNet.TimeScopes.Add(phenTime);
            baleWeightNet.OMCode = "G_BALE_NETWT_BH_C";
            baleWeightNet.Value = ginRecord.BaleWeightNet;
            baleWeightNet.UoMCode = "lbs";
            obsCollection.ObsIds.Add(baleWeightNet.Id.ReferenceId);
            _obs.Add(baleWeightNet);

            Obs tareWeightPredicted = new Obs();
            tareWeightPredicted.TimeScopes.Add(phenTime);
            tareWeightPredicted.OMCode = "G_BALE_TAREWT_BH_P";
            tareWeightPredicted.Value = ginRecord.TareWeightPredicted;
            tareWeightPredicted.UoMCode = "lbs";
            obsCollection.ObsIds.Add(tareWeightPredicted.Id.ReferenceId);
            _obs.Add(tareWeightPredicted);

            Obs fiberPremaMoistureContent = new Obs();
            fiberPremaMoistureContent.TimeScopes.Add(phenTime);
            fiberPremaMoistureContent.OMCode = "G_FIBER_MC_PREMA";
            fiberPremaMoistureContent.Value = ginRecord.FiberPremaMoistureContent;
            fiberPremaMoistureContent.UoMCode = "pct";
            obsCollection.ObsIds.Add(fiberPremaMoistureContent.Id.ReferenceId);
            _obs.Add(fiberPremaMoistureContent);

            Obs moistureContentSeed = new Obs();
            moistureContentSeed.TimeScopes.Add(phenTime);
            moistureContentSeed.OMCode = "G_SEED_MC_POSTGS";
            moistureContentSeed.Value = ginRecord.MoistureContentSeed;
            moistureContentSeed.UoMCode = "pct";
            obsCollection.ObsIds.Add(moistureContentSeed.Id.ReferenceId);
            _obs.Add(moistureContentSeed);

            Obs moistureContentSeedPredicted = new Obs();
            moistureContentSeedPredicted.TimeScopes.Add(phenTime);
            moistureContentSeedPredicted.OMCode = "G_SEED_MC_FIELD_P";
            moistureContentSeedPredicted.Value = ginRecord.MoistureContentSeedPredicted;
            moistureContentSeedPredicted.UoMCode = "pct";
            obsCollection.ObsIds.Add(moistureContentSeedPredicted.Id.ReferenceId);
            _obs.Add(moistureContentSeedPredicted);

            Obs seedWeight = new Obs();
            seedWeight.TimeScopes.Add(phenTime);
            seedWeight.OMCode = "G_SEED_WT_POSTGS";
            seedWeight.Value = ginRecord.SeedWeight;
            seedWeight.UoMCode = "lbs";
            obsCollection.ObsIds.Add(seedWeight.Id.ReferenceId);
            _obs.Add(seedWeight);

            Obs seedWeightPredicted = new Obs();
            seedWeightPredicted.TimeScopes.Add(phenTime);
            seedWeightPredicted.OMCode = "G_SEED_WT_POSTGS_P";
            seedWeightPredicted.Value = ginRecord.SeedWeightPredicted;
            seedWeightPredicted.UoMCode = "lbs";
            obsCollection.ObsIds.Add(seedWeightPredicted.Id.ReferenceId);
            _obs.Add(seedWeightPredicted);

            Obs baleMoistureContent = new Obs();
            baleMoistureContent.TimeScopes.Add(phenTime);
            baleMoistureContent.OMCode = "G_BALE_MC_BH";
            baleMoistureContent.Value = ginRecord.BaleMoistureContent;
            baleMoistureContent.UoMCode = "pct";
            obsCollection.ObsIds.Add(baleMoistureContent.Id.ReferenceId);
            _obs.Add(baleMoistureContent);

            Obs baleFuelDryer = new Obs();
            baleFuelDryer.TimeScopes.Add(phenTime);
            baleFuelDryer.OMCode = "G_BALEFUEL_GAL_DRYER";
            baleFuelDryer.Value = ginRecord.BaleFuelDryer;
            baleFuelDryer.UoMCode = "gal";
            obsCollection.ObsIds.Add(baleFuelDryer.Id.ReferenceId);
            _obs.Add(baleFuelDryer);

            Obs baleFuelDryerPredicted = new Obs();
            baleFuelDryerPredicted.TimeScopes.Add(phenTime);
            baleFuelDryerPredicted.OMCode = "G_BALEFUEL_GAL_DRYER_P";
            baleFuelDryerPredicted.Value = ginRecord.BaleFuelDryerPredicted;
            baleFuelDryerPredicted.UoMCode = "gal";
            obsCollection.ObsIds.Add(baleFuelDryerPredicted.Id.ReferenceId);
            _obs.Add(baleFuelDryerPredicted);

            Obs baleFuelCostDryer = new Obs();
            baleFuelCostDryer.TimeScopes.Add(phenTime);
            baleFuelCostDryer.OMCode = "G_BALEFUEL_COST_DRYER";
            baleFuelCostDryer.Value = ginRecord.BaleFuelCostDryer;
            baleFuelCostDryer.UoMCode = "$";
            obsCollection.ObsIds.Add(baleFuelCostDryer.Id.ReferenceId);
            _obs.Add(baleFuelCostDryer);

            Obs baleFuelCostDryerPredicted = new Obs();
            baleFuelCostDryerPredicted.TimeScopes.Add(phenTime);
            baleFuelCostDryerPredicted.OMCode = "G_BALEFUEL_COST_DRYER_P";
            baleFuelCostDryerPredicted.Value = ginRecord.BaleFuelCostDryerPredicted;
            baleFuelCostDryerPredicted.UoMCode = "$";
            obsCollection.ObsIds.Add(baleFuelCostDryerPredicted.Id.ReferenceId);
            _obs.Add(baleFuelCostDryerPredicted);

            Obs baleFuelMoistureAdded = new Obs();
            baleFuelMoistureAdded.TimeScopes.Add(phenTime);
            baleFuelMoistureAdded.OMCode = "G_BALEFUEL_GAL_MOISTADD";
            baleFuelMoistureAdded.Value = ginRecord.BaleFuelMoistureAdded;
            baleFuelMoistureAdded.UoMCode = "gal";
            obsCollection.ObsIds.Add(baleFuelMoistureAdded.Id.ReferenceId);
            _obs.Add(baleFuelMoistureAdded);

            Obs baleFuelMoistureAddedPredicted = new Obs();
            baleFuelMoistureAddedPredicted.TimeScopes.Add(phenTime);
            baleFuelMoistureAddedPredicted.OMCode = "G_BALEFUEL_GAL_MOISTADD_P";
            baleFuelMoistureAddedPredicted.Value = ginRecord.BaleFuelMoistureAddedPredicted;
            baleFuelMoistureAddedPredicted.UoMCode = "gal";
            obsCollection.ObsIds.Add(baleFuelMoistureAddedPredicted.Id.ReferenceId);
            _obs.Add(baleFuelMoistureAddedPredicted);

            Obs baleFuelCostMoistureAdd = new Obs();
            baleFuelCostMoistureAdd.TimeScopes.Add(phenTime);
            baleFuelCostMoistureAdd.OMCode = "G_BALEFUEL_COST_MOISTAD";
            baleFuelCostMoistureAdd.Value = ginRecord.BaleFuelCostMoistureAdd;
            baleFuelCostMoistureAdd.UoMCode = "$";
            obsCollection.ObsIds.Add(baleFuelCostMoistureAdd.Id.ReferenceId);
            _obs.Add(baleFuelCostMoistureAdd);

            Obs baleFuelCostMoistureAddPredicted = new Obs();
            baleFuelCostMoistureAddPredicted.TimeScopes.Add(phenTime);
            baleFuelCostMoistureAddPredicted.OMCode = "G_BALEFUEL_COST_MOISTAD_P";
            baleFuelCostMoistureAddPredicted.Value = ginRecord.BaleFuelCostMoistureAddPredicted;
            baleFuelCostMoistureAddPredicted.UoMCode = "$";
            obsCollection.ObsIds.Add(baleFuelCostMoistureAddPredicted.Id.ReferenceId);
            _obs.Add(baleFuelCostMoistureAddPredicted);

            Obs totalFuelUse = new Obs();
            totalFuelUse.TimeScopes.Add(phenTime);
            totalFuelUse.OMCode = "G_BALEFUEL_TOTALGAL_NA";
            totalFuelUse.Value = ginRecord.TotalFuelUse;
            totalFuelUse.UoMCode = "gal";
            obsCollection.ObsIds.Add(baleFuelCostMoistureAddPredicted.Id.ReferenceId);
            _obs.Add(baleFuelCostMoistureAddPredicted);

            Obs totalFuelUsePredicted = new Obs();
            totalFuelUsePredicted.TimeScopes.Add(phenTime);
            totalFuelUsePredicted.OMCode = "G_BALEFUEL_TOTALGAL_NA_P";
            totalFuelUsePredicted.Value = ginRecord.TotalFuelUsePredicted;
            totalFuelUsePredicted.UoMCode = "gal";
            obsCollection.ObsIds.Add(totalFuelUsePredicted.Id.ReferenceId);
            _obs.Add(totalFuelUsePredicted);

            Obs totalFuelCost = new Obs();
            totalFuelCost.TimeScopes.Add(phenTime);
            totalFuelCost.OMCode = "G_BALEFUEL_TOTALCOST_NA";
            totalFuelCost.Value = ginRecord.TotalFuelCost;
            totalFuelCost.UoMCode = "$";
            obsCollection.ObsIds.Add(totalFuelCost.Id.ReferenceId);
            _obs.Add(totalFuelCost);

            Obs totalFuelCostPredicted = new Obs();
            totalFuelCostPredicted.TimeScopes.Add(phenTime);
            totalFuelCostPredicted.OMCode = "G_BALEFUEL_TOTALCOST_NA_P";
            totalFuelCostPredicted.Value = ginRecord.TotalFuelCost;
            totalFuelCostPredicted.UoMCode = "$";
            obsCollection.ObsIds.Add(totalFuelCostPredicted.Id.ReferenceId);
            _obs.Add(totalFuelCostPredicted);

            Obs baleElectricPower = new Obs();
            baleElectricPower.TimeScopes.Add(phenTime);
            baleElectricPower.OMCode = "G_BALE_ELECPOWER_GP";
            baleElectricPower.Value = ginRecord.BaleElectricPower;
            baleElectricPower.UoMCode = "kw";
            obsCollection.ObsIds.Add(baleElectricPower.Id.ReferenceId);
            _obs.Add(baleElectricPower);

            Obs baleElectricEnergy = new Obs();
            baleElectricEnergy.TimeScopes.Add(phenTime);
            baleElectricEnergy.OMCode = "G_BALE_ELECENERGY_GP";
            baleElectricEnergy.Value = ginRecord.BaleElectricEnergy;
            baleElectricEnergy.UoMCode = "kwh";
            obsCollection.ObsIds.Add(baleElectricEnergy.Id.ReferenceId);
            _obs.Add(baleElectricEnergy);

            Obs baleElectricEnergyPredicted = new Obs();
            baleElectricEnergyPredicted.TimeScopes.Add(phenTime);
            baleElectricEnergyPredicted.OMCode = "G_BALE_ELECENERGY_GP_P";
            baleElectricEnergyPredicted.Value = ginRecord.BaleElectricEnergyPredicted;
            baleElectricEnergyPredicted.UoMCode = "kwh";
            obsCollection.ObsIds.Add(baleElectricEnergyPredicted.Id.ReferenceId);
            _obs.Add(baleElectricEnergyPredicted);

            Obs moteWeight = new Obs();
            moteWeight.TimeScopes.Add(phenTime);
            moteWeight.OMCode = "G_MOTE_WT_MEASURED";
            moteWeight.Value = ginRecord.MoteWeight;
            moteWeight.UoMCode = "lbs";
            obsCollection.ObsIds.Add(moteWeight.Id.ReferenceId);
            _obs.Add(moteWeight);

            Obs moteWeightPost = new Obs();
            moteWeightPost.TimeScopes.Add(phenTime);
            moteWeightPost.OMCode = "G_MOTE_WT_POSTMP_C";
            moteWeightPost.Value = ginRecord.MoteWeightPost;
            moteWeightPost.UoMCode = "lbs";
            obsCollection.ObsIds.Add(moteWeightPost.Id.ReferenceId);
            _obs.Add(moteWeightPost);

            Obs moteWeightPostPredicted = new Obs();
            moteWeightPostPredicted.TimeScopes.Add(phenTime);
            moteWeightPostPredicted.OMCode = "G_MOTE_WT_POSTMP_P";
            moteWeightPostPredicted.Value = ginRecord.MoteWeightPostPredicted;
            moteWeightPostPredicted.UoMCode = "lbs";
            obsCollection.ObsIds.Add(moteWeightPostPredicted.Id.ReferenceId);
            _obs.Add(moteWeightPostPredicted);

            Obs trashWeightPile = new Obs();
            trashWeightPile.TimeScopes.Add(phenTime);
            trashWeightPile.OMCode = "G_TRASH_WT_PILE";
            trashWeightPile.Value = ginRecord.TrashWeightPile;
            trashWeightPile.UoMCode = "lbs";
            obsCollection.ObsIds.Add(trashWeightPile.Id.ReferenceId);
            _obs.Add(trashWeightPile);

            Obs trashWeightPilePredicted = new Obs();
            trashWeightPilePredicted.TimeScopes.Add(phenTime);
            trashWeightPilePredicted.OMCode = "G_TRASH_WT_PILE_P";
            trashWeightPilePredicted.Value = ginRecord.TrashWeightPilePredicted;
            trashWeightPilePredicted.UoMCode = "lbs";
            obsCollection.ObsIds.Add(trashWeightPilePredicted.Id.ReferenceId);
            _obs.Add(trashWeightPilePredicted);

            Obs moduleColorGrade = new Obs();
            moduleColorGrade.TimeScopes.Add(phenTime);
            moduleColorGrade.OMCode = "G_MODULE_COLORGRADE_MF";
            moduleColorGrade.Value = ginRecord.ModuleColorGrade;
            moduleColorGrade.UoMCode = "";
            obsCollection.ObsIds.Add(moduleColorGrade.Id.ReferenceId);
            _obs.Add(moduleColorGrade);

            Obs moduleLeafGrade = new Obs();
            moduleLeafGrade.TimeScopes.Add(phenTime);
            moduleLeafGrade.OMCode = "G_MODULE_LEAFGRADE_MF";
            moduleLeafGrade.Value = ginRecord.ModuleLeafGrade;
            moduleLeafGrade.UoMCode = "";
            obsCollection.ObsIds.Add(moduleLeafGrade.Id.ReferenceId);
            _obs.Add(moduleLeafGrade);

            Obs baleColorGrade = new Obs();
            baleColorGrade.TimeScopes.Add(phenTime);
            baleColorGrade.OMCode = "G_BALE_COLORGRADE_BH";
            baleColorGrade.Value = ginRecord.BaleColorGrade;
            baleColorGrade.UoMCode = "";
            obsCollection.ObsIds.Add(baleColorGrade.Id.ReferenceId);
            _obs.Add(baleColorGrade);

            Obs baleLeafGrade = new Obs();
            baleLeafGrade.TimeScopes.Add(phenTime);
            baleLeafGrade.OMCode = "G_BALE_LEAFGRADE_BH";
            baleLeafGrade.Value = ginRecord.BaleLeafGrade;
            baleLeafGrade.UoMCode = "";
            obsCollection.ObsIds.Add(baleLeafGrade.Id.ReferenceId);
            _obs.Add(baleLeafGrade);

            return obsCollection;
        }

        public static AgGateway.ADAPT.ApplicationDataModel.LoggedData.Load MapGinRecord(PublisherDataModel.GinRecord ginRecord, AgGateway.ADAPT.ApplicationDataModel.LoggedData.Load load)
        {
            //Transform the native object into the ADAPT object
            ContextItem record = new ContextItem();
            record.Code = "G_1GOSG_LOAD";

            ContextItem loadID = new ContextItem();
            loadID.Code = "G_LOAD_ID";
            loadID.Value = ginRecord.LoadID;
            record.NestedItems.Add(loadID);

            ContextItem loadModuleSetID = new ContextItem();
            loadModuleSetID.Code = "G_LOAD_MODULESETID_NA";
            loadModuleSetID.Value = ginRecord.LoadModuleSetID;
            record.NestedItems.Add(loadModuleSetID);

            ContextItem baleModuleID = new ContextItem();
            baleModuleID.Code = "G_BALE_MODULEID_NA";
            baleModuleID.Value = ginRecord.BaleModuleID;
            record.NestedItems.Add(baleModuleID);

            ContextItem moduleType = new ContextItem();
            moduleType.Code = "G_MODULE_TYPE_NA";
            moduleType.Value = ginRecord.ModuleType;
            record.NestedItems.Add(moduleType);

            ContextItem comments = new ContextItem();
            comments.Code = "G_LOG_COMMENT_NA";
            comments.Value = ginRecord.Comments;
            record.NestedItems.Add(comments);

            load.ContextItems.Add(record);

            return load;
        }
    }
}