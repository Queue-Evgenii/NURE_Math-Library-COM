using System;
public class ComplexMath
{
	public void  AddInterval(int an, int ak, int bn, int bk, out int cn, out int ck)
		{
		cn=an+bn;
		ck=ak+bk;
		}
	public void  SubstractInterval(int an, int ak, int bn, int bk, out int cn, out int ck)
		{
		cn=an-bk;
		ck=ak-bn;
		}
	public void  MultiplyInterval(int an, int ak, int bn, int bk, out int cn, out int ck)
		{
		int rk,r,r1,r2;
		r1=an*bn; r2=an*bk; r=Math.Min(r1,r2); 
		r1=ak*bn; r2=ak*bk; rk=Math.Min(r1,r2);
		cn=Math.Min(r,rk);
		r1=an*bn; r2=an*bk; r=Math.Max(r1,r2);
		r1=ak*bn; r2=ak*bk; rk=Math.Max(r1,r2);
		ck=Math.Max(r,rk);
		}
		public void  DivideInterval(int an, int ak, int bn, int bk, out int cn, out int ck)
		{
		int a,b,c,d,aa,bb;
		a=an*(1/bk);
		b=an*(1/bn);
		c=ak*(1/bk);
		d=ak*(1/bn);
		aa=Math.Min(a,b);
		bb=Math.Min(c,d);
		cn=Math.Min(aa,bb);
		aa=Math.Max(a,b);
		bb=Math.Max(c,d);
		ck=Math.Max(aa,bb);
		}
}
