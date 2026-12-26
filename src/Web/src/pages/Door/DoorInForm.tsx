import { PropsWithChildren, useEffect, useState } from "react";
import Label from "../../components/form/Label";
import Select from "../../components/form/Select";
import { FormField } from "../../components/form/template/FormTemplate";
import { ReaderType } from "../../enum/ReaderType";
import { FormProp, FormType } from "../../model/Form/FormProp";
import { DoorDto } from "../../model/Door/DoorDto";
import Switch from "../../components/form/switch/Switch";
import { Options } from "../../model/Options";
import { readerAddress, readerBaudrate } from "../../model/Door/ReaderOption";
import { AeroReaderMetadata } from "../../model/Door/AeroReaderMetadata";
import { ReaderMode } from "../../enum/ReaderMode";
import { Vendor } from "../../enum/Vendor";
import { ReaderDirection } from "../../enum/DoorDirection";
import Button from "../../components/ui/button/Button";

type ExtraProps = {
  moduleOption: Options[];
  readerOption: Options[];
};

const DoorInForm: React.FC<PropsWithChildren<FormProp<DoorDto> & ExtraProps>> = ({
  dto,
  setDto,
  type,
  moduleOption,
  readerOption,
  handleChange,
  handleClick,
  setIsNext
}) => {
  const [readerType, setReaderType] = useState<ReaderMode>(ReaderMode.wiegand);
  const isFinished = dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.slotNo == -1 || dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.slotNo == undefined ;
  const isReadOnly = type == FormType.INFO;
  const isModuleSelected = dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.deviceModule.guid  == "" || dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.deviceModule  == undefined;


  // NEW: Automatically validate whenever name or deviceGuid changes
  useEffect(() => {
    if (setIsNext) {

      let isValid = false;
      // 1. Safely find the reader (might be undefined)
      const readerIn = dto.readers.find(x => x.readerDirection === ReaderDirection.In);

      // 2. Extract values safely, providing fallbacks if undefined
      const moduleGuid = readerIn?.deviceModule.guid || "";
      const slotNo = readerIn?.slotNo ?? -1;
      const address = (readerIn?.metadata as AeroReaderMetadata)?.address ?? -1;
      const baudrate = (readerIn?.metadata as AeroReaderMetadata)?.baudrate ?? -1;

      if(type == FormType.INFO || type == FormType.UPDATE){
        setReaderType(readerIn?.mode ?? ReaderMode.wiegand)
      }

      if (dto.device.guid !== "") {
        handleChange({
          target: {
            name: "deviceGuid",
            value: dto.device.guid ?? ""
          }
        } as React.ChangeEvent<HTMLInputElement>);
      }

      if (moduleGuid !== "") {
        handleChange({
          target: {
            name: "readerIn.module",
            value: moduleGuid
          }
        } as React.ChangeEvent<HTMLInputElement>);
      }



      // 3. Perform the validation check safely
      isValid = moduleGuid.trim() !== "" && slotNo !== -1;

      if (readerIn?.mode == ReaderMode.osdp && isValid) {
        isValid = address !== -1 && baudrate !== -1;
      }

      console.log("DoorInForm isValid:", isValid);
      setIsNext(isValid); // This will now successfully run!
    }
  }, [dto.readers, setIsNext]); // Simplified dependency array


  return (
    <div className="grid grid-cols-2 gap-5">
      <FormField>
        <Label htmlFor="readerIn.module">Module</Label>
        <Select
          isString={true}
          disabled={isReadOnly || dto.device.guid == ""}
          name="readerIn.module"
          disabledMessage="Please select device"
          options={moduleOption}
          placeholder="Select Option"
          onChange={(e) => {
            handleChange(e)
            setDto((prev) => ({
              ...prev,
              readers: [...prev.readers,
              {
                slotNo: -1,
                mode: ReaderMode.wiegand,
                metadata: {
                  address: -1,
                  baudrate: -1,
                  autoDiscover: 0x00,
                  tracing: 0x00,
                  secureChannel: 0x00
                },
                vendor: Vendor.aero,
                readerDirection: ReaderDirection.In,
                deviceModule:{
                  guid:e.target.value,
                  name:moduleOption.find(x => x.value == e.target.value)?.label ?? "",
                  vendor:null
                } 
              }
              ]
            }))
          }


          }
          className="dark:bg-dark-900"
          defaultValue={
            dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.deviceModule.guid ?? ""
          }
        />
      </FormField>
      <FormField>
        <Label htmlFor="readerIn.type">Type</Label>
        <Select
          disabled={isReadOnly || dto.readers.length == 0 || dto.readers.find(x => x.readerDirection == ReaderDirection.In) == undefined}
          name="readerIn.type"
          options={[
            {
              label: "Wiegand",
              value: ReaderType.wiegand,
              description: "",
              isTaken: false,
            },
            {
              label: "OSDP",
              value: ReaderType.odsp,
              description: "",
              isTaken: false,
            },
          ]}
          placeholder="Select Option"
          onChange={(e) => {
            setReaderType(Number(e.target.value));
            setDto((prev) => ({
              ...prev,
              readers: prev.readers.map((reader) =>
                reader.readerDirection == ReaderDirection.In ? {
                  ...reader,
                  mode: Number(e.target.value)
                } : reader
              )
            }))
          }}
          className="dark:bg-dark-900"
          defaultValue={
            dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.mode
          }
        />
      </FormField>

      <FormField>
        <Label htmlFor="readerIn.slot">Slot No</Label>
        {/* <Select
          disabled={type == FormType.INFO || dto.readers.length == 0 || dto.readers.find(x => x.readerDirection == ReaderDirection.In) == undefined}
          name="readerIn.slot"
          options={readerOption}
          placeholder="Select Option"
          onChange={(e) =>
            setDto(prev => ({
              ...prev,
              readers: prev.readers.map((reader) =>
                reader.readerDirection == ReaderDirection.In ? { ...reader, slotNo: Number(e.target.value) } : reader
              )
            }))
          }
          className="dark:bg-dark-900"
          defaultValue={dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.slotNo ?? -1}
        /> */}
        <Button disabled={isReadOnly || isModuleSelected} name="select.slot" onClick={handleClick} variant={isFinished ? "primary" : "green" }>
          {isFinished ? "Select Slot" : "Selected"}
        </Button>
      </FormField>
      {readerType == ReaderMode.osdp && (
        <>
          <FormField>
            <Label htmlFor="readerIn.address">Address</Label>
            <Select
              disabled={isReadOnly || dto.readers.length == 0 || dto.readers.find(x => x.readerDirection == ReaderDirection.In) == undefined || dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.slotNo == -1}
              name="readerIn.address"
              options={readerAddress}
              placeholder="Select Option"
              disabledMessage="Please select slot"
              onChange={(e) =>
                setDto(prev => ({
                  ...prev,
                  readers: prev.readers.map((reader) =>
                    reader.readerDirection == ReaderDirection.In ? {
                      ...reader, metadata: {
                        ...(reader.metadata as AeroReaderMetadata),
                        address: Number(e.target.value)
                      }
                    } : reader
                  )
                }))
              }
              className="dark:bg-dark-900"
              defaultValue={
                (dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.metadata as AeroReaderMetadata)?.address ?? -1
              }
            />
          </FormField>
          <FormField>
            <Label htmlFor="readerIn.baudrate">Baudrate</Label>
            <Select
              disabled={isReadOnly || dto.readers.length == 0 || dto.readers.find(x => x.readerDirection == ReaderDirection.In) == undefined || dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.slotNo == -1}
              name="readerIn.baudrate"
              disabledMessage="Please select slot"
              options={readerBaudrate}
              placeholder="Select Option"
              onChange={(e) =>
                setDto(prev => ({
                  ...prev,
                  readers: prev.readers.map((reader) =>
                    reader.readerDirection == ReaderDirection.In ? {
                      ...reader, metadata: {
                        ...(reader.metadata as AeroReaderMetadata),
                        baudrate: Number(e.target.value)
                      }
                    } : reader
                  )
                }))
              }
              className="dark:bg-dark-900"
              defaultValue={
                (dto.readers.find(x => x.readerDirection == ReaderDirection.In)?.metadata as AeroReaderMetadata)?.baudrate ?? -1
              }
            />
          </FormField>
          <FormField>
            <div className="mt-3">
              <Switch
                disabled={isReadOnly || dto.readers.length == 0 || dto.readers.find(x => x.readerDirection == ReaderDirection.In) == undefined}
                label="Auto Discover"
                defaultChecked={true}
                onChange={(checked: boolean) => {

                  setDto(prev => ({
                    ...prev,
                    readers: prev.readers.map((reader) =>
                      reader.readerDirection == ReaderDirection.In ? {
                        ...reader, metadata: {
                          ...(reader.metadata as AeroReaderMetadata),
                          autoDiscover: checked ? 0x00 : 0x08
                        }
                      } : reader
                    )
                  }))

                }}
              />
            </div>
            <div className="mt-3">
              <Switch
                disabled={isReadOnly || dto.readers.length == 0 || dto.readers.find(x => x.readerDirection == ReaderDirection.In) == undefined}
                label="Tracing"
                defaultChecked={false}
                onChange={(checked: boolean) => {

                  setDto(prev => ({
                    ...prev,
                    readers: prev.readers.map((reader) =>
                      reader.readerDirection == ReaderDirection.In ? {
                        ...reader, metadata: {
                          ...(reader.metadata as AeroReaderMetadata),
                          tracing: checked ? 0x10 : 0x00
                        }
                      } : reader
                    )
                  }))
                }}
              />
            </div>
            <div className="mt-3">
              <Switch
                disabled={isReadOnly || dto.readers.length == 0 || dto.readers.find(x => x.readerDirection == ReaderDirection.In) == undefined}
                label="Secure Channel"
                defaultChecked={false}
                onChange={(checked: boolean) => {

                  setDto(prev => ({
                    ...prev,
                    readers: prev.readers.map((reader) =>
                      reader.readerDirection == ReaderDirection.In ? {
                        ...reader, metadata: {
                          ...(reader.metadata as AeroReaderMetadata),
                          secureChannel: checked ? 0x80 : 0x00,
                        }
                      } : reader
                    )
                  }))
                }}
              />
            </div>
          </FormField>
        </>
      )}
    </div>
  );
};

export default DoorInForm;
