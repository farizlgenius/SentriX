using SharedKernel.Helpers;

namespace Core.Domain.Entities;

public sealed class Card : BaseDomain
{
      public short Bits { get; private set; }
      public int Fac { get; private set; }
      public long CardNumber { get; private set; }

      public Card(short bits, int fac, long cardNumber)
      {
            ValidationHelper.NotMinus(bits, nameof(Bits));
            ValidationHelper.NotMinus(cardNumber, nameof(CardNumber));
            Bits = bits;
            Fac = fac;
            CardNumber = cardNumber;
      }

      public Card(Guid guid, short bits, int fac, long cardNumber) : base(guid)
      {
            ValidationHelper.NotMinus(bits, nameof(Bits));
            ValidationHelper.NotMinus(cardNumber, nameof(CardNumber));
            Bits = bits;
            Fac = fac;
            CardNumber = cardNumber;
      }

}