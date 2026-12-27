import React, { PropsWithChildren, useEffect } from "react";
import { FormProp, FormType } from "../../model/Form/FormProp";
import { DoorDto } from "../../model/Door/DoorDto";
import { FormField } from "../../components/form/template/FormTemplate";
import Label from "../../components/form/Label";
import Select from "../../components/form/Select";
import { Options } from "../../model/Options";
import { InputMode } from "../../enum/InputMode";
import { Vendor } from "../../enum/Vendor";

import Input from "../../components/form/input/InputField";
import Button from "../../components/ui/button/Button";
import { AeroInteriorPushButtonMetadata } from "../../model/Door/AeroInteriorPushButtonMetadata";

type ExtraProps = {
      moduleOption: Options[]
      inputOption: Options[]
};

const InteriorPushButtonForm: React.FC<PropsWithChildren<FormProp<DoorDto> & ExtraProps>> = ({
      dto,
      setDto,
      type,
      handleChange,
      moduleOption,
      inputOption,
      handleClick,
      setIsNext
}) => {

      const isFinished = dto.interiorPushButton?.slotNo == undefined || dto.interiorPushButton?.slotNo == -1;
      const isReadOnly = type == FormType.INFO;
      const isModuleSelected = dto.interiorPushButton?.deviceModule.guid == "" || dto.interiorPushButton?.deviceModule == undefined;

      useEffect(() => {
            if (setIsNext) {
                  let isValid = false;
                  // 1. Safely find the reader (might be undefined)
                  const interiorPushButton = dto.interiorPushButton;

                  // 2. Extract values safely, providing fallbacks if undefined
                  const moduleGuid = interiorPushButton?.deviceModule.guid || "";
                  const slotNo = interiorPushButton?.slotNo ?? -1;

                  if (moduleGuid !== "") {
                        if (moduleGuid !== "") {
                              handleChange({
                                    target: {
                                          name: "interiorPushButton.module",
                                          value: moduleGuid
                                    }
                              } as React.ChangeEvent<HTMLInputElement>);
                        }
                  }

                  // 3. Perform the validation check safely
                  isValid = moduleGuid.trim() !== "" && slotNo !== -1;


                  console.log("interiorPushButtonForm isValid:", isValid);
                  setIsNext(isValid); // This will now successfully run!
            }
      }, [dto.interiorPushButton, setIsNext]); // Simplified dependency array

      return (
            <div className="grid grid-cols-2 gap-5">
                  <FormField>
                        <Label htmlFor="interiorPushButton.module">Module</Label>
                        <Select
                              isString={true}
                              disabled={isReadOnly || dto.device.guid == ""}
                              placeholder="Not set"
                              disabledMessage="Please select device"
                              name="interiorPushButton.module"
                              options={moduleOption}
                              onChange={(e) => {
                                    setDto((prev) => ({
                                          ...prev,
                                          interiorPushButton: {
                                                slotNo: -1,
                                                vendor: Vendor.aero,
                                                deviceModule: {
                                                      guid: e.target.value,
                                                      name: null,
                                                      vendor: null
                                                },
                                                metadata: {
                                                      mode: InputMode.NC,
                                                      debounce: 2,
                                                      holdTime: 2,
                                                      longPress: 0
                                                }
                                          }
                                    }))
                                    handleChange(e)
                              }
                              }
                              className="dark:bg-dark-900"
                              defaultValue={dto.interiorPushButton?.deviceModule.guid ?? ""}
                        />
                  </FormField>
                  <FormField>
                        <Label htmlFor="interiorPushButton.slot">Slot No</Label>
                        <Button disabled={isReadOnly || isModuleSelected} name="select.slot" onClick={handleClick} variant={isFinished ? "primary" : "green"}>
                              {isFinished ? "Select Slot" : "Selected"}
                        </Button>
                  </FormField>
                  <FormField>
                        <Label htmlFor="interiorPushButton.mode">Input Mode</Label>
                        <Select
                              disabled={isReadOnly || dto.interiorPushButton?.deviceModule.guid == "" || dto.interiorPushButton?.deviceModule == undefined}
                              disabledMessage="Please select module"
                              name="interiorPushButton.mode"
                              options={[
                                    {
                                          label: "Normally Close",
                                          value: InputMode.NC
                                    },
                                    {
                                          label: "Normally Open",
                                          value: InputMode.NO
                                    },
                                    {
                                          label: "Standard Noraml 1K Active 2K",
                                          value: InputMode.StandardN1A2
                                    },
                                    {
                                          label: "Standard Noraml 2K Active 1K",
                                          value: InputMode.StandardN2A1
                                    }
                              ]}
                              onChange={(e) =>
                                    setDto((prev) => ({
                                          ...prev,
                                          interiorPushButton: prev.interiorPushButton != null ?
                                                {
                                                      ...prev.interiorPushButton,
                                                      metadata: {
                                                            ...(prev.interiorPushButton.metadata as AeroInteriorPushButtonMetadata),
                                                            mode: Number(e.target.value)
                                                      }
                                                }
                                                :
                                                prev.interiorPushButton
                                    }))
                              }
                              className="dark:bg-dark-900"
                              defaultValue={
                                    (dto.interiorPushButton?.metadata as AeroInteriorPushButtonMetadata)?.mode ?? InputMode.NC
                              }
                        />
                  </FormField>
                  <FormField>
                        <Label htmlFor="interiorPushButton.debounce">Debounce</Label>
                        <Input
                              disabled={isReadOnly || dto.interiorPushButton?.deviceModule.guid == "" || dto.interiorPushButton?.deviceModule == undefined}
                              type="number" min="0" max="15"
                              value={(dto.interiorPushButton?.metadata as AeroInteriorPushButtonMetadata)?.debounce ?? 0}
                              onChange={(e) =>
                                    setDto(prev => ({
                                          ...prev,
                                          interiorPushButton: prev.interiorPushButton != null ?
                                                {
                                                      ...prev.interiorPushButton,
                                                      metadata: {
                                                            ...(prev.interiorPushButton.metadata as AeroInteriorPushButtonMetadata),
                                                            debounce: Number(e.target.value)
                                                      }
                                                }
                                                :
                                                prev.interiorPushButton
                                    }))
                              }
                        />
                  </FormField>
                  <FormField>
                        <Label htmlFor="interiorPushButton.holdTime">Hold Time</Label>
                        <Input
                              disabled={isReadOnly || dto.interiorPushButton?.deviceModule.guid == "" || dto.interiorPushButton?.deviceModule == undefined}
                              type="number" min="2" max="15"
                              defaultValue={2}
                              value={(dto.interiorPushButton?.metadata as AeroInteriorPushButtonMetadata)?.holdTime ?? 2}
                              onChange={(e) =>
                                    setDto(prev => ({
                                          ...prev,
                                          interiorPushButton: prev.interiorPushButton != null ?
                                                {
                                                      ...prev.interiorPushButton,
                                                      metadata: {
                                                            ...(prev.interiorPushButton.metadata as AeroInteriorPushButtonMetadata),
                                                            holdTime: Number(e.target.value)
                                                      }
                                                }
                                                :
                                                prev.interiorPushButton
                                    }))
                              }
                        />
                  </FormField>
                  <FormField>
                        <Label>ilPB In - Longpress</Label>
                        <Input type="number" defaultValue={0} value={(dto.interiorPushButton?.metadata as AeroInteriorPushButtonMetadata)?.longPress} onChange={e => setDto(prev => ({
                              ...prev,
                              interiorPushButton: prev.interiorPushButton == null ? null : {
                                    ...prev.interiorPushButton,
                                    metadata: {
                                          ...prev.interiorPushButton.metadata as AeroInteriorPushButtonMetadata,
                                          longPress: Number(e.target.value)
                                    }
                              }
                        }))} />
                  </FormField>
            </div>
      );
};

export default InteriorPushButtonForm;
