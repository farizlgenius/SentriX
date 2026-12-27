import { PropsWithChildren, useEffect, useState } from "react";
import { FormProp, FormType } from "../../model/Form/FormProp";
import { DoorDto } from "../../model/Door/DoorDto";
import { FormField } from "../../components/form/template/FormTemplate";
import Label from "../../components/form/Label";
import Input from "../../components/form/input/InputField";
import Select from "../../components/form/Select";
import { DoorType } from "../../enum/DoorType";
import { Options } from "../../model/Options";
import { DoorExtendFeatureType } from "../../enum/DoorExtendFeatureType";
import { InputMode } from "../../enum/InputMode";
import { DriveMode } from "../../enum/DriveMode";
import { OfflineMode } from "../../enum/OfflineMode";


type ExtraProps = {
  deviceOption: Options[];
  fetchDevice: () => Promise<void>;
};

const DoorGeneralForm: React.FC<PropsWithChildren<FormProp<DoorDto> & ExtraProps>> = ({
  dto,
  type,
  deviceOption,
  handleChange,
  fetchDevice,
  setDto,
  setIsNext
}) => {
  const isReadOnly = type == FormType.INFO;
  //const [deviceOption,setDeviceOption] = useState<Options[]>([]);

  useEffect(() => {
    fetchDevice();
  }, [])

  // NEW: Automatically validate whenever name or deviceGuid changes
  useEffect(() => {
    if (setIsNext) {
      // .trim() ensures spaces aren't counted as valid input
      const isValid = dto.name.trim() !== "" && dto.device.guid?.trim() !== "";
      setIsNext(isValid);
    }
  }, [dto.name, dto.device.guid, setIsNext]);


  return (
    <div className="grid grid-cols-2 gap-5">
      <FormField>
        <Label>Name</Label>
        <Input
          name="name"
          placeholder="Door name"
          disabled={isReadOnly}
          type="text"
          onChange={(e) => {

            setDto(prev => ({
              ...prev,
              name: e.target.value
            }))


          }
          }
          value={dto.name}
        />
      </FormField>
      {/* <FormField>
        <Label>Vendor</Label>
        <Select
          disabled={isReadOnly}
          name="vendor"
          options={[
            {
              label: "Aero",
              value: Vendor.aero,
            },
            {
              label: "Amico",
              value: Vendor.amico,
            }
          ]}
          onChange={(e) => {
            setDto(prev => ({
          ...prev,
          vendor: Number(e.target.value)
        }))

          }
            
          }
          defaultValue={dto.vendor}
        />
      </FormField> */}
      <FormField>
        <Label>Type</Label>
        <Select
          disabled={isReadOnly}
          name={"type"}
          options={[
            {
              label: "In/Out",
              value: DoorType.Dual,
            },
            {
              label: "Single",
              value: DoorType.Single,
            }
          ]}
          onChange={(e) => {
            setDto(prev => ({
              ...prev,
              type: Number(e.target.value)
            }))


          }


          }
          defaultValue={dto.type}
        />
      </FormField>
      <FormField>
        <Label>Device</Label>
        <Select
          isString={true}
          disabled={isReadOnly || dto.name == ""}
          name={"device"}
          disabledMessage={"Please fill name"}
          options={deviceOption}
          onChange={(e) => {
            setDto(prev => ({
              ...prev,
              device: {
                guid: e.target.value,
                name: deviceOption.find(x => x.value == e.target.value)?.label ?? "",
                vendor: Number(deviceOption.find(x => x.value == e.target.value)?.description)
              }
            }))
            handleChange(e)

          }
          }
          defaultValue={dto.device.guid ?? ""}
        />
      </FormField>
      <FormField>
        <Label>Extended Feature</Label>
        <Select
          disabled={isReadOnly || dto.device.guid == ""}
          name="extend"
          options={
            [

              {
                label: "None",
                value: DoorExtendFeatureType.NONE,
              },
              {
                label: "Classroom",
                value: DoorExtendFeatureType.CLASSROOM,
              },
              {
                label: "Office",
                value: DoorExtendFeatureType.OFFICE,
              },
              {
                label: "Privacy",
                value: DoorExtendFeatureType.PRIVACY,
              },
              {
                label: "Apartment",
                value: DoorExtendFeatureType.APARTMENT,
              }
            ]}
          onChange={(e) => {
            setDto(prev => ({
              ...prev,
              extendFeatureType: Number(e.target.value),
              interiorPushButton: Number(e.target.value) == DoorExtendFeatureType.NONE ? null : {
                slotNo: 0,
                deviceModule: {
                  guid: "",
                  name: null,
                  vendor: null
                },
                mode: InputMode.NO,
                metadata: {
                  mode: InputMode.NC,
                  debounce: 2,
                  holdTime: 0,
                  longPress: 0
                }
              },
              interiorPushButtonOutput: Number(e.target.value) == DoorExtendFeatureType.NONE ? null : {
                slotNo: 0,
                deviceModule: {
                  guid: "",
                  name: null,
                  vendor: null
                },
                metadata: {
                  driveMode: DriveMode.Normal,
                  offlineMode: OfflineMode.NoChange
                }
              },
            }))

          }

          }
          defaultValue={dto.extendFeatureType}
        />
      </FormField>
    </div>
  );
};

export default DoorGeneralForm;
