import React, { PropsWithChildren, useEffect, useState } from 'react'
import ComponentCard from '../../components/common/ComponentCard';
import Label from '../../components/form/Label';
import Input from '../../components/form/input/InputField';
import Button from '../../components/ui/button/Button';
import { CardFormatDto } from '../../model/CardFormat/CardFormatDto';
import { Card } from '../UiElements/Card';
import { CardComponent } from '../../model/CardFormat/CardComponent';
import { FormProp, FormType } from '../../model/Form/FormProp';


// Global Variable



const CardFormatForm: React.FC<PropsWithChildren<FormProp<CardFormatDto>>> = ({ type, setDto, handleClick,dto }) => {
  const [selectObject, setSelectObject] = useState<CardComponent[]>([])
  const [cards, setCards] = useState<CardComponent[]>([])
  const [refresh, setRefresh] = useState<boolean>(false);
  const toggleRefresh = () => setRefresh(!refresh);

  const handleAdvanceCardClick = (event: React.MouseEvent<HTMLDivElement>, data: CardComponent, index: number) => {
    //setSelectObject(prev => prev.map(d => d.num == dto.num) ? selectObject.filter(a => a.num !== dto.num) : [...prev, data]);
    setSelectObject(prev => {
      const exists = prev.some(i => i.num === data.num);
      if (exists) {
        return prev.filter(t => t.num !== data.num)
      } else {
        return [...prev, data]
      }
    })
    setCards(prev => prev.map(a => a.num == data.num ? { ...a, active: !a.active } : a))

  };


  const handleClickInside = (e: React.MouseEvent<HTMLButtonElement>) => {
    switch (e.currentTarget.name) {
      case "odd":
        console.log(selectObject)
        setCards(prev => prev.map(a => selectObject.some(b => b.num == a.num) ? { ...a, odd: !a.odd, active: false } : a))
        setSelectObject([])
        break;
      case "even":
        console.log(selectObject)
        setCards(prev => prev.map(a => selectObject.some(b => b.num == a.num) ? { ...a, even: !a.even, active: false } : a))
        setSelectObject([])
        break;
      case "data":
        setCards(prev => prev.map(a => selectObject.some(b => b.num == a.num) ? { ...a, data: !a.data, active: false } : a))
        setSelectObject(prev => prev.map(a => ({ ...a, data: !a.data, active: false })))
        setSelectObject([])
        break;
      case "fac":
        setCards(prev => prev.map(a => selectObject.some(b => b.num == a.num) ? { ...a, fac: !a.fac, active: false } : a))
        setSelectObject(prev => prev.map(a => ({ ...a, fac: !a.fac, active: false })))
        setSelectObject([])
        break;
      case "reset":
        setDto(dto);
        toggleRefresh()
        break;
      default:
        break;
    }
  }


  useEffect(() => {
    setCards(prev => prev.map(a => ({...a, 
      odd: a.num >= Number(dto.OddParityLoc) && a.num < Number(dto.OddParityLoc) + Number(dto.OddParityLen) && dto.OddParityLoc > -1 ? true : false,
      even: a.num >= Number(dto.EvenParityLoc) && a.num < Number(dto.EvenParityLoc) + Number(dto.EvenParityLen) && dto.EvenParityLoc > -1 ? true : false, 
      fac: a.num >= Number(dto.FacLoc) && a.num < Number(dto.FacLoc) + Number(dto.FacLen) && dto.FacLoc > -1 ? true : false, 
      data: a.num >= Number(dto.CardNoLoc) && a.num < Number(dto.CardNoLoc) + Number(dto.CardNoLen) && dto.CardNoLoc > -1 ? true : false, 
    })))
  }, [dto])



  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setDto((prev) => ({ ...prev, [e.target.name]: e.target.value }))
  }
  useEffect(() => {
    setDto(prev => ({
      ...prev,
      peLn: 0,
      peLoc: -1,
      poLn: 0,
      poLoc: -1,
      fcLn: 0,
      fcLoc: -1,
      chLn: 0,
      chLoc: -1
    }))
    setCards(Array.from({ length: dto.bits }).map((_, i) => ({ num: i, data: false, fac: false, odd: false, even: false, active: false })));
  }, [dto.bits, refresh]);
  //className='h-[60vh] overflow-y-auto hidden-scroll'
  return (
    <ComponentCard title="Add Card Format">

      {/* {scanCard && <Modals isWide={false} body={<ScanCard onStartScan={handleStartScan} />} closeToggle={() => setScanCard(false)} />} */}

      <div className="flex justify-center flex-col gap-6 sm:flex-row sm:gap-8">
        <div className='flex flex-col gap-1'>
          <Label htmlFor="name">Name</Label>
          <Input disabled={type == FormType.INFO} name="name" type="text" id="name" onChange={handleChange} value={dto.name}/>
        </div>
        <div className='flex flex-col gap-1'>
          <Label htmlFor="fac">Facility</Label>
          <Input disabled={type == FormType.INFO} name="fac" type="text" id="fac" onChange={handleChange} value={dto.fac}  />
        </div>
        <div className='flex flex-col gap-1'>
          <Label htmlFor="bits">Bits</Label>
          <Input disabled={type == FormType.INFO} name="bits" type="number" id="bits" onChange={handleChange} value={dto.bits} />
        </div>
      </div >
      <div className='grid grid-cols-4 gap-4'>
        <div className="flex justify-center flex-col gap-6 sm:flex-row sm:gap-8">
          <div className="flex items-center justify-center bg-gray-100 rounded-xl dark:bg-gray-800 p-5 gap-5">
            <div className='flex flex-col gap-1 justify-center'>
              <h3 className="text-base font-medium text-gray-800 dark:text-white/90">
                Odd
              </h3>
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="OddParityLoc">Start</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="OddParityLoc" type="number" id="OddParityLoc" onChange={handleChange} value={dto.OddParityLoc} defaultValue={dto.OddParityLoc} />
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="OddParityLen">Length</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="OddParityLen" type="number" id="OddParityLen" onChange={handleChange} value={dto.OddParityLen} defaultValue={dto.OddParityLen} />
            </div>
          </div>
        </div >
        <div className="flex justify-center flex-col gap-6 sm:flex-row sm:gap-8">
          <div className="flex items-center justify-center bg-gray-100 rounded-xl dark:bg-gray-800 p-5 gap-5">
            <div className='flex flex-col gap-1 justify-center'>
              <h3 className="text-base font-medium text-gray-800 dark:text-white/90">
                Even
              </h3>
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="EvenParityLoc">Start</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="EvenParityLoc" type="number" id="EvenParityLoc" onChange={handleChange} value={dto.EvenParityLoc} />
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="EvenParityLen">Length</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="EvenParityLen" type="number" id="EvenParityLen" onChange={handleChange} value={dto.EvenParityLen} />
            </div>
          </div>
        </div>


        <div className="flex justify-center flex-col gap-6 sm:flex-row sm:gap-8">
          <div className="flex items-center justify-center bg-gray-100 rounded-xl dark:bg-gray-800 p-5 gap-5">
            <div className='flex flex-col gap-1 justify-center'>
              <h3 className="text-base font-medium text-gray-800 dark:text-white/90">
                Facility
              </h3>
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="FacLoc">Start</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="FacLoc" type="number" id="FacLoc" onChange={handleChange} value={dto.FacLoc} />
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="FacLen">Length</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="FacLen" type="number" id="FacLen" onChange={handleChange} value={dto.FacLen} />
            </div>
          </div>

        </div >
        <div className="flex justify-center flex-col gap-6 sm:flex-row sm:gap-8">
          <div className="flex items-center justify-center bg-gray-100 rounded-xl dark:bg-gray-800 p-5 gap-5">
            <div className='flex flex-col gap-1 justify-center'>
              <h3 className="text-base font-medium text-gray-800 dark:text-white/90">
                Data
              </h3>
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="CardNoLoc">Start</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="CardNoLoc" type="number" id="CardNoLoc" onChange={handleChange} value={dto.CardNoLoc} defaultValue={dto.CardNoLoc} />
            </div>
            <div className='flex flex-col gap-1'>
              <Label htmlFor="CardNoLen">Length</Label>
              <Input disabled={type == FormType.INFO} className='w-20' name="CardNoLen" type="number" id="CardNoLen" onChange={handleChange} value={dto.CardNoLen} defaultValue={dto.CardNoLen} />
            </div>
          </div>

        </div>


      </div>



      <div className='flex justify-center flex-col gap-5 p-5'>
        <div className='flex flex-wrap gap-2 justify-center'>
          {cards.map((data, i) =>
            <Card key={i} data={data} handleCardClick={(e) => handleAdvanceCardClick(e, data, i)} />
          )}
        </div>
        <div className="flex justify-center gap-2">
          <Button disabled={type == FormType.INFO} startIcon={<div
            className={`w-3 h-3 rounded-full bg-blue-500 shadow-sm`}
          ></div>} onClickWithEvent={handleClickInside} name='odd' className='w-50' variant='outline'>Odd Parity</Button>
          <Button disabled={type == FormType.INFO} startIcon={<div
            className={`w-3 h-3 rounded-full bg-orange-500 shadow-sm`}
          ></div>} onClickWithEvent={handleClickInside} name='even' className='w-50' variant='outline'>Even Parity</Button>
          <Button disabled={type == FormType.INFO} startIcon={
            <div
              className={`w-3 h-3 rounded-full bg-green-500 shadow-sm`}
            ></div>
          } onClickWithEvent={handleClickInside} name='data' className='w-50' variant='outline'>Card Data</Button>
          <Button disabled={type == FormType.INFO} startIcon={<div
            className={`w-3 h-3 rounded-full bg-yellow-500 shadow-sm`}
          ></div>} onClickWithEvent={handleClickInside} name='fac' className='w-50' variant='outline'>Facility</Button>
        </div>
        <div className='flex justify-center gap-4'>
          <Button disabled={type == FormType.INFO} name={type == FormType.CREATE ? 'create' : 'update'} onClickWithEvent={handleClick} className='w-50'>{type == FormType.CREATE ? 'Create' : 'Update'}</Button>
          <Button name='cancle' onClickWithEvent={handleClick} className='w-50' variant='danger'>Cancel</Button>
          <Button disabled={type == FormType.INFO} name='reset' onClickWithEvent={handleClickInside} className='w-50' >Reset</Button>
        </div>

      </div>


    </ComponentCard >
  )
}

export default CardFormatForm