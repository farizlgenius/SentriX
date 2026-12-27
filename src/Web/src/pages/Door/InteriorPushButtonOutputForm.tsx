import React, { PropsWithChildren, useEffect } from "react";
import { FormProp, FormType } from "../../model/Form/FormProp";
import { DoorDto } from "../../model/Door/DoorDto";
import { FormField, FormGrid } from "../../components/form/template/FormTemplate";
import Label from "../../components/form/Label";
import Select from "../../components/form/Select";
import { Options } from "../../model/Options";
import { Vendor } from "../../enum/Vendor";
import Input from "../../components/form/input/InputField";
import { AeroRelayMetadata } from "../../model/Door/AeroRelayMetadata";
import { DriveMode } from "../../enum/DriveMode";
import { OfflineMode } from "../../enum/OfflineMode";
import { StrikeMode } from "../../enum/StrikeMode";
import Switch from "../../components/form/switch/Switch";
import Button from "../../components/ui/button/Button";
import { AeroInteriorPushButtonOutputMetadata } from "../../model/Door/AeroInteriorPushButtonOutputMetadata";

type ExtraProps = {
      moduleOption: Options[]
};


const InteriorPushButtonOutputForm: React.FC<PropsWithChildren<FormProp<DoorDto> & ExtraProps>> = ({
      dto,
      setDto,
      type,
      moduleOption,
      handleClick,
      handleChange,
      setIsNext
}) => {
      const isFinished = dto.interiorPushButtonOutput?.slotNo == undefined || dto.interiorPushButtonOutput?.slotNo == -1;
      const isReadOnly = type == FormType.INFO;
      const isModuleSelected = dto.interiorPushButtonOutput?.deviceModule.guid == "" || dto.interiorPushButtonOutput?.deviceModule == undefined;

      // NEW: Automatically validate whenever name or deviceGuid changes
      useEffect(() => {
            if (setIsNext) {

                  // 2. Extract values safely, providing fallbacks if undefined
                  const moduleGuid = dto.interiorPushButtonOutput?.deviceModule.guid || "";
                  const slotNo = dto.interiorPushButtonOutput?.slotNo ?? -1;

                  if (moduleGuid !== "") {
                        if (moduleGuid !== "") {
                              handleChange({
                                    target: {
                                          name: "interiorPushButtonOutput.module",
                                          value: moduleGuid
                                    }
                              } as React.ChangeEvent<HTMLInputElement>);
                        }
                  }

                  // 3. Perform the validation check safely
                  const isValid = moduleGuid.trim() !== "" && slotNo !== -1;

                  console.log("DoorOutForm isValid:", isValid);
                  setIsNext(isValid); // This will now successfully run!
            }
      }, [dto.interiorPushButtonOutput, setIsNext]); // Simplified dependency array




      return (
            <div className="grid grid-cols-2 gap-5">
                  <FormField>
                        <Label>ilPB Out - Module</Label>
                        <Select
                              isString={true}
                              disabled={isReadOnly}
                              name="interiorPushButtonOutput.module"
                              options={moduleOption}
                              placeholder="Select Option"
                              onChange={(e) => {
                                    handleChange(e)
                                    setDto(prev => ({
                                          ...prev,
                                          interiorPushButtonOutput: prev.interiorPushButtonOutput == null ? null : {
                                                slotNo: -1,
                                                deviceModule: {
                                                      guid: e.target.value,
                                                      name: null,
                                                      vendor: null
                                                },
                                                metadata: {
                                                      driveMode: DriveMode.Normal,
                                                      offlineMode: OfflineMode.NoChange
                                                }
                                          }
                                    }))
                              }
                              }
                              className="dark:bg-dark-900"
                              defaultValue={dto.interiorPushButtonOutput?.deviceModule.guid ?? ""}
                        />
                  </FormField>
                  <FormField>
                        <Label>ilPB Out - Slot</Label>
                        <Button disabled={isReadOnly || isModuleSelected} name="select.slot" onClick={handleClick} variant={isFinished ? "primary" : "green"}>
                              {isFinished ? "Select Slot" : "Selected"}
                        </Button>
                  </FormField>

                  <FormField>
                        <Label htmlFor="relay.relayMode">Drive Mode</Label>
                        <Select
                              disabled={isReadOnly || dto.interiorPushButtonOutput == null || dto.interiorPushButtonOutput?.slotNo == -1}
                              disabledMessage="Please select slot"
                              name="strkMode"
                              options={[
                                    {
                                          label: DriveMode[DriveMode.Inverted],
                                          value: DriveMode.Inverted
                                    },
                                    {
                                          label: DriveMode[DriveMode.Normal],
                                          value: DriveMode.Normal
                                    }
                              ]}
                              onChange={(e) => {
                                    setDto((prev) => ({
                                          ...prev,
                                          interiorPushButtonOutput: prev.interiorPushButtonOutput != null ?
                                                {
                                                      ...prev.interiorPushButtonOutput,
                                                      metadata: {
                                                            ...(prev.interiorPushButtonOutput.metadata as AeroInteriorPushButtonOutputMetadata),
                                                            driveMode: Number(e.target.value)
                                                      }
                                                }
                                                :
                                                prev.interiorPushButtonOutput
                                    }));
                              }}
                              className="dark:bg-dark-900"
                              defaultValue={
                                    (dto.interiorPushButtonOutput?.metadata as AeroInteriorPushButtonOutputMetadata)?.driveMode ?? -1
                              }
                        />
                  </FormField>
                  <FormField>
                        <Label htmlFor="relay.relayMode">Offline Mode</Label>
                        <Select
                              disabled={isReadOnly || dto.interiorPushButtonOutput == null || dto.interiorPushButtonOutput?.slotNo == -1}
                              disabledMessage="Please select slot"
                              name="strkMode"
                              options={[
                                    {
                                          label: OfflineMode[OfflineMode.Active],
                                          value: OfflineMode.Active
                                    },
                                    {
                                          label: OfflineMode[OfflineMode.Inactive],
                                          value: OfflineMode.Inactive
                                    },
                                    {
                                          label: OfflineMode[OfflineMode.NoChange],
                                          value: OfflineMode.NoChange
                                    }
                              ]}
                              onChange={(e) => {
                                    setDto((prev) => ({
                                          ...prev,
                                          interiorPushButtonOutput: prev.interiorPushButtonOutput != null ?
                                                {
                                                      ...prev.interiorPushButtonOutput,
                                                      metadata: {
                                                            ...(prev.interiorPushButtonOutput.metadata as AeroInteriorPushButtonOutputMetadata),
                                                            offlineMode: Number(e.target.value)
                                                      }
                                                }
                                                :
                                                prev.interiorPushButtonOutput
                                    }));
                              }}
                              className="dark:bg-dark-900"
                              defaultValue={
                                    (dto.interiorPushButtonOutput?.metadata as AeroInteriorPushButtonOutputMetadata)?.offlineMode ?? -1
                              }
                        />
                  </FormField>


            </div>
      );
};

export default InteriorPushButtonOutputForm;
