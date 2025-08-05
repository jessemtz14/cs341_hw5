(*
CS 341 - Spring 2025
Homework 5
main.fs

Jesse Martinez
658653608
3/19/2025

This file contains the implementation of functions required in Homework 5.
The functions included are:
    - sum4x1TR : a tail-recursive function that uses a helper function to compute the sum of (4*x+1) in each element in the list
    - sum4x1HO : a higher-order function that computes the sum of (4*x+1) to each element in the list 
    - transpose : a recursive function that transposes a list of 3-tuples into a list of 3 lists
    - numbersInRange : a function that creates a list of integers between two numbers
                       If the second number is less than the first, the list is in decreasing order (VICE VERSA)
*)

namespace homework

module hw05 =
    
    //
    // NOTE: all types, functions in the module must be indented.
    //

    // helper function of sum4x1TR with an accumulator
    let rec _sum4x1TR L accum = 
        match L with
        //base case: empty list
        | [] -> accum 
        // Recursive case: add 4x+1 to the head element pass the tail to get the rest of the list
        | hd :: tl -> _sum4x1TR tl (accum + (4 * hd + 1)) 
    //
    // sum4x1TR L
    //
    // Given a list L of integers, computes sum(4x+1) where
    // x represents each element in L.
    // 
    // Example: sum4x1TR [3; 1; 2] => 27
    // 
    // NOTE: write a tail-recursive version using a helper function;
    // do not change the API of the original sum4x1TR function.
    //
    let sum4x1TR L =
        _sum4x1TR L 0 // handles base case
    //
    // sum4x1HO L
    //
    // Given a list L of integers, computes sum(4x+1) where
    // x represents each element in L.
    // 
    // Example: sum4x1HO [3; 1; 2] => 27
    // 
    // NOTE: write this using a higher-order approach, 
    // using one or more of only the following functions: 
    //    List.map, List.iter, List.filter, List.reduce.
    //

    let sum4x1HO L =
        // compute 4*x+1 to each element in the list
        let mappedList = List.map (fun x -> 4 * x + 1) L
        //from the previous list, check to see if there are any values and return them
        match mappedList with
        | [] -> 0 //base case: empty list returns a sum of 0
        | _ -> List.reduce (+) mappedList //adds the elements together to one summed element
    // //
    // // transpose LT
    // //
    // // Given a list of tuples, where each tuple consists of 3 integers,
    // // transpose the list so that the "rows" and "columns" are swapped. 
    // // The result will be a list of lists.
    // //
    // // Example:
    // //   transpose [ (1, 2, 3); (11, 12, 13) ]
    // //     => [ [1; 11]; [2; 12]; [3; 13] ]
    // //   transpose [] => [ []; []; [] ]
    // //
    // // You must solve using recursion; tail recursion is not necessary.
    // //
    let rec transpose LT =
        match LT with 
        // base case: empty list of tuples. return 3 empty lists 
        | [] -> [ []; []; [] ]
        // add the tuple elements and process the rest
        | (a, b, c) :: tail -> 
            //process the remaining tuples with a recursive call in the match statement to get the rest of the elements
            match transpose tail with
            // deconstruct the tuple and return 3 lists of the transposed elements of the remaining tuples
            | [l1; l2; l3] -> 
                //prepend each element of the tuple to the corresponding list
                [a::l1; b::l2; c::l3]
    // //
    // // numbersInRange num1 num2
    // //
    // // Create and return a list containing all integers
    // // within a given range.
    // // If num2 is less than num1, the list should be in
    // // decreasing order.
    // // 
    // // Examples: numbersInRange 1 5    => [1; 2; 3; 4; 5]
    // //           numbersInRange 2 -1   => [2; 1; 0; -1]
    // //           numbersInRange 10 10  => [10]
    // // 
    // // You can solve using recursion, or higher-order, or both; 
    // // tail recursion is not necessary.
    // //
    let rec numbersInRange num1 num2 =
        match num1, num2 with
        // base case: if they are equal, return a single element
        |num1, num2 when num1 = num2 -> [num1]
        // if num1 is less than num2... 
        |num1, num2 when num1 < num2 ->
            // build a list in increasing order within the range of the 2 numbers
            num1 :: numbersInRange (num1 + 1) num2
        // if num1 is greater than num2...
        |num1, num2 ->
            // build a list in decreasing order within the range of the 2 numbers
            num1 :: numbersInRange (num1 - 1) num2

            