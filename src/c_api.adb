package body C_API is

   function My_Func (a : int) return int is
   begin
      return a * 2;
   end My_Func;


   function Trippler (a : int) return int is
   begin
      return a * 3;
   end Trippler;

end C_API;