package sorular;
import java.util.*;
public class soru10 {

	public static void main(String[] args) {
		for(int X=1; X<=100; X++)
			for(int Y=1; Y<=100; Y++) {
				if (X*X+Y*Y==35)
					System.out.println("X2+Y2=90 için X="+X+" Y="+Y );
				if(X*X+Y*Y==61)
					System.out.println("X2+Y2=61 için X="+X+" Y="+Y);
			}

	}

}
