(*
CS 341 - Spring 2025
Homework 5
main.fs

Jesse Martinez
658653608
3/19/2025

This file contails the test cases for homework 5. It verifies the correctness 
of functions implemented in hw05.fs, incliding:
    - sum4x1TR (4 * x + 1 tail recursive implementation)
    - sum4x1HO (4 * x + 1 higher-order implementation)
    - transpose (list of tuples transposition)
    - numbersInRange (generate a list of integers in a specific range)

The test cases cover various scenarios such as multiple elements, edge cases with empty or single element lists, 
and cases with negative numbers. 
*)
open homework

//##################################################################
//
// main
//
[<EntryPoint>]
let main argv =
    printfn "Running test cases..."
    printfn ""

    // Test Case 1: does sum4x1TR work on a list with multiple elements?
    // Input: [3; 1; 2]
    // Expected Output: 27
    let L1 = [3; 1; 2]
    printfn "Test Case: does sum4x1TR work on a list with multiple elements?"
    let actualResult1 = hw05.sum4x1TR L1
    let expectedResult1 = 27
    if actualResult1 = expectedResult1 then
        printfn "Test Case passed!"
        printfn "  sum4x1TR %A correctly returned: %A" L1 actualResult1
    else
        printfn "Test Case 1 failed."
        printfn "  sum4x1TR %A returned: %A" L1 actualResult1
        printfn "  The expected output is: %A" expectedResult1
    printfn ""

    // Write your own test cases here

    // Test case 2: Does sum4x1TR work on an empty list?
    // Input: [] 
    // Expected output: 0
    let L2 = []
    printfn "Test case: Does sum4x1TR work on an empty list?" 
    let actualResult2 = hw05.sum4x1TR L2
    let expectedResult2 = 0
    if actualResult2 = expectedResult2 then
        printfn "Test Case passed!"
        printfn "  sum4x1TR %A correctly returned %A" L2 actualResult2
    else
        printfn "Test Case failed."
        printfn "  sum4x1TR %A returned: %A" L2 actualResult2
        printfn "  The expected output is: %A" expectedResult2
    printfn ""

    // Test case 2: Does sum4x1TR work on a list with one element
    // Input: [5] 
    // Expected output: 21
    let L3 = [5]
    printfn "Test case: Does sum4x1TR work on a list with one element?" 
    let actualResult3 = hw05.sum4x1TR L3
    let expectedResult3 = 21
    if actualResult3 = expectedResult3 then
        printfn "Test Case 2 passed!"
        printfn "  sum4x1TR %A correctly returned %A" L3 actualResult3
    else
        printfn "Test Case 2 failed."
        printfn "  sum4x1TR %A returned: %A" L3 actualResult3
        printfn "  The expected output is: %A" expectedResult3
    printfn ""

    // Test case: Does sum4x1TR work on a list with one negative number?
    // Input: [-1] 
    // Expected output: -3
    let L4 = [-1]
    printfn "Test case: Does sum4x1TR work on a list with a negative number?" 
    let actualResult4 = hw05.sum4x1TR L4
    let expectedResult4 = -3
    if actualResult4 = expectedResult4 then
        printfn "Test Case passed!"
        printfn "  sum4x1TR %A correctly returned %A" L4 actualResult4
    else
        printfn "Test Case failed."
        printfn "  sum4x1TR %A returned: %A" L4 actualResult4
        printfn "  The expected output is: %A" expectedResult4
    printfn ""

    // Test case: Does sum4x1TR work on a list with one negative number?
    // Input: [-1; -2; -3]
    // Expected output: -21
    let L5 = [-1; -2; -3]
    printfn "Test case: Does sum4x1TR work on a list with negative numbers?" 
    let actualResult5 = hw05.sum4x1TR L5
    let expectedResult5 = -21
    if actualResult5 = expectedResult5 then
        printfn "Test Case passed!"
        printfn "  sum4x1TR %A correctly returned %A" L5 actualResult5
    else
        printfn "Test Case failed."
        printfn "  sum4x1TR %A returned: %A" L5 actualResult5
        printfn "  The expected output is: %A" expectedResult5
    printfn ""
    // Test Case: Does sum4x1HO work on a list with multiple elements
    // Input: [3;1;2]
    // Expected Result: 27


    let L = []
    printfn "Test case: Does sum4x1HO work on an empty list?"
    let actualResult = hw05.sum4x1HO L
    let expectedResult = 0
    if actualResult = expectedResult then
        printfn "Test Case passed!"
        printfn "  sum4x1HO %A correctly returned: %A" L actualResult
    else
        printfn "Test Case failed."
        printfn "  sum4x1HO %A returned: %A" L actualResult
        printfn "  The expected output is: %A" expectedResult
    printfn ""
    // Test Case: Does sum4x1HO work on a list with one element
    // Input: [3]
    // Expected Result: 13
    let L = [3]
    printfn "Test case: Does sum4x1HO work on a list with one element?"
    let actualResult = hw05.sum4x1HO L
    let expectedResult = 13
    if actualResult = expectedResult then
        printfn "Test Case passed!"
        printfn "  sum4x1HO %A correctly returned: %A" L actualResult
    else
        printfn "Test Case failed."
        printfn "  sum4x1HO %A returned: %A" L actualResult
        printfn "  The expected output is: %A" expectedResult
    printfn ""
    // Test Case: Does sum4x1HO work on a list with one negative element
    // Input: [-1]
    // Expected Result: 27
    let L = [-1]
    printfn "Test case: Does sum4x1HO work on a list with one negative element?"
    let actualResult = hw05.sum4x1HO L
    let expectedResult = -3
    if actualResult = expectedResult then
        printfn "Test Case passed!"
        printfn "  sum4x1HO %A correctly returned: %A" L actualResult
    else
        printfn "Test Case failed."
        printfn "  sum4x1HO %A returned: %A" L actualResult
        printfn "  The expected output is: %A" expectedResult
    printfn ""
    // Test Case: Does sum4x1HO work on a list with multiple elements
    // Input: [3;1;2]
    // Expected Result: 27
    let L = [3;1;2]
    printfn "Test case: Does sum4x1HO work on a list with multiple elements?"
    let actualResult = hw05.sum4x1HO L
    let expectedResult = 27
    if actualResult = expectedResult then
        printfn "Test Case passed!"
        printfn "  sum4x1HO %A correctly returned: %A" L actualResult
    else
        printfn "Test Case failed."
        printfn "  sum4x1HO %A returned: %A" L actualResult
        printfn "  The expected output is: %A" expectedResult
    printfn ""
    // Test Case 3: Does sum4x1HO work on a list with multiple elements (large numbers)
    // Input: [20;30;40]
    // Expected Result: 363
    let L = [20;30;40]
    printfn "Test case: Does sum4x1HO work on a list with multiple elements (large numbers)?"
    let actualResult = hw05.sum4x1HO L
    let expectedResult = 363
    if actualResult = expectedResult then
        printfn "Test Case passed!"
        printfn "  sum4x1HO %A correctly returned: %A" L actualResult
    else
        printfn "Test Case failed."
        printfn "  sum4x1HO %A returned: %A" L actualResult
        printfn "  The expected output is: %A" expectedResult
    printfn ""
    // Test Case 3: Does sum4x1HO work on a list with multiple elements (mixed signs)
    // Input: [3;-1;2]
    // Expected Result: 
    let L = [3;-1;2]
    printfn "Test case: Does sum4x1HO work on a list with multiple elements?"
    let actualResult = hw05.sum4x1HO L
    let expectedResult = 19
    if actualResult = expectedResult then
        printfn "Test Case passed!"
        printfn "  sum4x1HO %A correctly returned: %A" L actualResult
    else
        printfn "Test Case failed."
        printfn "  sum4x1HO %A returned: %A" L actualResult
        printfn "  The expected output is: %A" expectedResult
    printfn ""
    //////////////////////////////////////////////////////
    //transpose test cases
    // Test Case: Does  work on transpose a list
    // Input: [ (1,2,3); (11,12,13)]
    // Expected Result: [[1; 11]; [2; 12]; [3; 13]]
    let testTuples = [ (1,2,3); (11,12,13)]
    printfn "Test Case: does transpose work on a list with multiple tuples?"
    let actualTranspose = hw05.transpose testTuples
    let expectedTranspose = [[1; 11]; [2; 12]; [3; 13]]
    if actualTranspose = expectedTranspose then
        printfn "Test passed! transpose %A correctly returned: %A" testTuples actualTranspose
    else
        printfn "Test failed. transpose %A\n  returned: %A but expected: %A" testTuples actualTranspose expectedTranspose
    printfn ""
    // Test Case: Does  work on transpose a list with empty list
    // Input: []
    // Expected Result: [[];[];[]]
    let testTuples = []
    printfn "Test Case: does transpose work on a list with empty list?"
    let actualTranspose = hw05.transpose testTuples
    let expectedTranspose = [[];[];[]]
    if actualTranspose = expectedTranspose then
        printfn "Test passed! transpose %A correctly returned: %A" testTuples actualTranspose
    else
        printfn "Test failed. transpose %A\n  returned: %A but expected: %A" testTuples actualTranspose expectedTranspose
    printfn ""
    // Test Case: Does  work on transpose a list with negative numbers
    // Input: [ (1,2,3); (11,12,13)]
    // Expected Result: [[1; 11]; [2; 12]; [3; 13]]
    let testTuples = [ (-1,-2,-3); (-11,-12,-13)]
    printfn "Test Case: does transpose work on a list with negative tuples?"
    let actualTranspose = hw05.transpose testTuples
    let expectedTranspose = [[-1; -11]; [-2; -12]; [-3; -13]]
    if actualTranspose = expectedTranspose then
        printfn "Test passed! transpose %A correctly returned: %A" testTuples actualTranspose
    else
        printfn "Test failed. transpose %A\n  returned: %A but expected: %A" testTuples actualTranspose expectedTranspose
    printfn ""
    //////////////////////////////////////////////////////
    // numbers in range tests
    // Test Case: numbersInRange for increasing order
    // Input: numbersInRange 1 5
    // Expected Output: [1; 2; 3; 4; 5]
    let increasingRange = hw05.numbersInRange 1 5
    let expectedIncreasing = [1; 2; 3; 4; 5]
    printfn "Test Case: numbersInRange for increasing order (1 to 5)"
    if increasingRange = expectedIncreasing then
        printfn "Test passed! numbersInRange 1 5 correctly returned: %A" increasingRange
    else
        printfn "Test failed! numbersInRange 1 5\n  returned: %A but expected: %A" increasingRange expectedIncreasing
    printfn ""
    // Test Case: numbersInRange for same number
    // Input: numbersInRange 5 5
    // Expected Output: [5]
    let increasingRange = hw05.numbersInRange 5 5
    let expectedIncreasing = [5]
    printfn "Test Case: numbersInRange for same number (5)"
    if increasingRange = expectedIncreasing then
        printfn "Test passed! numbersInRange 5 5 correctly returned: %A" increasingRange
    else
        printfn "Test failed! numbersInRange 5 5\n  returned: %A but expected: %A" increasingRange expectedIncreasing
    printfn ""
    // Test Case: numbersInRange for same number (negative)
    // Input: numbersInRange -1 -1
    // Expected Output: [-1]
    let increasingRange = hw05.numbersInRange -1 -1
    let expectedIncreasing = [-1]
    printfn "Test Case: numbersInRange for same number (-1)"
    if increasingRange = expectedIncreasing then
        printfn "Test passed! numbersInRange -1 -1 correctly returned: %A" increasingRange
    else
        printfn "Test failed! numbersInRange -1 -1\n  returned: %A but expected: %A" increasingRange expectedIncreasing
    printfn ""
    // Test Case: numbersInRange for increasing order (larger list)
    // Input: numbersInRange 2 10
    // Expected Output: [2; 3; 4; 5; 6; 7; 8; 9; 10]
    let increasingRange = hw05.numbersInRange 2 10
    let expectedIncreasing = [2; 3; 4; 5; 6; 7; 8; 9; 10]
    printfn "Test Case: numbersInRange for increasing order (2 to 10)"
    if increasingRange = expectedIncreasing then
        printfn "Test passed! numbersInRange 2 10 correctly returned: %A" increasingRange
    else
        printfn "Test failed! numbersInRange 2 10\n  returned: %A but expected: %A" increasingRange expectedIncreasing
    printfn ""
    // Test Case: numbersInRange for increasing order (larger list)
    // Input: numbersInRange -5 -3
    // Expected Output: [-5;-4;-3]
    let increasingRange = hw05.numbersInRange -5 -3
    let expectedIncreasing = [-5; -4;-3]
    printfn "Test Case: numbersInRange for increasing order (-5 to -3)"
    if increasingRange = expectedIncreasing then
        printfn "Test passed! numbersInRange -5 -3 correctly returned: %A" increasingRange
    else
        printfn "Test failed! numbersInRange -5 -3\n  returned: %A but expected: %A" increasingRange expectedIncreasing
    printfn ""
    // Test Case: numbersInRange for decreasing order
    // Input: numbersInRange 2 -1   
    // Expected output: [2; 1; 0; -1]
    let decreasingRange = hw05.numbersInRange 2 -1
    let expectedDecreasing = [2; 1; 0; -1]
    printfn "Test Case: numbersInRange for decreasing order from 2 to -1"
    if decreasingRange = expectedDecreasing then
        printfn "Test passed! numbersInRange 2 -1 correctly returned: %A" decreasingRange
    else
        printfn "Test failed! numbersInRange 2 -1\n  returned: %A but expected: %A" decreasingRange expectedDecreasing
    printfn ""
    // Test Case: numbersInRange for decreasing order
    // Input: numbersInRange 2 -7   
    // Expected output: [2; 1; 0; -1; -2; -3; -4; -5; -6; -7]
    let decreasingRange = hw05.numbersInRange 2 -7
    let expectedDecreasing = [2; 1; 0; -1; -2; -3; -4; -5; -6; -7]
    printfn "Test Case: numbersInRange for decreasing order from 2 to -7"
    if decreasingRange = expectedDecreasing then
        printfn "Test passed! numbersInRange 2 -7 correctly returned: %A" decreasingRange
    else
        printfn "Test failed! numbersInRange 2 -7\n  returned: %A but expected: %A" decreasingRange expectedDecreasing
    printfn ""
    // Test Case: numbersInRange for decreasing order
    // Input: numbersInRange 2 -7   
    // Expected output: [2; 1; 0; -1; -2; -3; -4; -5; -6; -7]
    let decreasingRange = hw05.numbersInRange 10 5
    let expectedDecreasing = [10; 9; 8;7;6;5]
    printfn "Test Case: numbersInRange for decreasing order from 10 to 5"
    if decreasingRange = expectedDecreasing then
        printfn "Test passed! numbersInRange 10 5 correctly returned: %A" decreasingRange
    else
        printfn "Test failed! numbersInRange 10 5\n  returned: %A but expected: %A" decreasingRange expectedDecreasing
    // //////////////////////////////////////////////////////
    printfn ""
    printfn "Done!"
    0